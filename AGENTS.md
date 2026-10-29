# AGENTS.md

## Build, Run & Deploy

- Requires the .NET 10 SDK (`net10.0`). Solution is `koa-api.slnx`; all production projects live under `src/`.
- `dotnet build` (repo root, builds all projects) or `dotnet build src/Api/Api.csproj` (Api references the rest). Build succeeds, but the codebase currently emits ~90 nullable (`CS8618`/`CS8602`/etc.) warnings — do not treat "0 warnings" as the baseline.
- `dotnet run --project src/Api` → `http://localhost:5261` (default `http` launch profile in `src/Api/Properties/launchSettings.json`).
- No test projects yet, so `dotnet test` is a no-op. Also no `.editorconfig`, `global.json`, `Directory.Packages.props`, or dotnet-tool manifest — package versions are pinned inline in each `.csproj`.
- CI: `.github/workflows/docker-publish.yml` builds the Docker image and pushes it to Docker Hub (repo `koa-api`) on push to `main` and `dev`, using `DOCKERHUB_USERNAME` / `DOCKERHUB_TOKEN` repo secrets. The image push triggers the Render deploy hook. No other pipelines.

## Docker

- The Dockerfile lives at `src/Api/Dockerfile` (VS-generated), but the build **context must be the repo root** — its `COPY` paths (`src/Api/Api.csproj`, etc.) are root-relative. Build with `docker build -f src/Api/Dockerfile -t koa-api .` from the repo root (CI uses `context: .` + `file: ./src/Api/Dockerfile`).
- The root `.dockerignore` (the one applied for a root context) excludes `**/bin`, `**/obj`, and `**/appsettings*.json`, so the image ships with **no config**. Supply `ConnectionStrings__DefaultDbConnection`, `Storage__ServiceUrl`, `Storage__AccessKey`, `Storage__SecretKey`, `Clerk__Authority`, `Clerk__SecretKey`, `AzureCommunicationServices__ConnectionString`, etc. as env vars at runtime or startup/features fail.
- The container listens on `8080` (`ASPNETCORE_HTTP_PORTS`) and runs as non-root (`USER $APP_UID`); expose/route port 8080.
- `app.UseHttpsRedirection()` runs alongside an unconfigured `UseForwardedHeaders()`; behind an ingress that terminates TLS this can loop. Set `ASPNETCORE_FORWARDEDHEADERS_ENABLED=true` in the container.

## Config & Secrets (read before running)

- `src/Api/appsettings.json` and `src/Api/appsettings.Development.json` are **gitignored** (`.gitignore` lines 484-485). A fresh clone has no config: `ConnectionStrings:DefaultDbConnection` is null, and `Program.cs` builds the `NpgsqlDataSource` from it *before* the host is built, so the app throws at startup.
- These files hold real credentials (Clerk, DB password, Azure Communication Services, S3-compatible storage). Do not commit them; recreate from env vars or user-secrets on a fresh clone.

## Architecture

Clean Architecture, four projects (dependency direction enforced by project references):

```
Api → Application → Domain
Api → Infrastructure → Domain
Application → Infrastructure   # Application references Infrastructure (unusual, but intentional)
```

- **Api** — entrypoint, controllers, all DI wiring in `src/Api/Program.cs`.
- **Application** — CQRS commands/queries, handlers, validators, organized as `{Feature}/Commands|Queries/...`.
- **Domain** — entities, enums, DTOs/models, interfaces, `Result<T>`, `ErrorCodes`, `ValidationBehavior`.
- **Infrastructure** — EF Core (PostgreSQL), repositories, Clerk webhook dispatch, email, storage.

## CQRS Flow

```
Controller → IMediator.Send(...) → Handler → Result<T> → result.ToActionResult()
```

- Handlers return `Domain.Behaviors.Result<T>.Success(data)` / `.Failure(message, ErrorCodes.X)` — never `IActionResult`.
- `src/Api/Extensions/ResultExtension.ToActionResult()` maps `ErrorCodes` → HTTP status; unmapped codes become 500.
- Mutating handlers write an `AuditLog` via `IAuditLogRepository` (an `AuditLogActions` constant, JSON-serialized `Values`, Clerk user id + client IP). Follow this for new mutating handlers.
- Namespaces do **not** always match folder names: `src/Application/Category/Queries/GetPagedResult/` declares `Application.Category.Queries.GetAll`, and `src/Application/Users/Queries/GetProfile/` declares `Application.Users.Queries.Me`. Trust the existing `namespace`, not the folder path.

## MediatR & Validation Gotchas

- `Program.cs` repeats `AddMediatR(cfg => cfg.RegisterServicesFromAssembly(typeof(SomeHandler).Assembly))` ~25 times, but every command/query/notification handler lives in the single `Application` assembly. Any one line discovers them all, so you do **not** need a new registration line for a new handler in Application (Clerk notification handlers included). Add one only if handlers ever move to another assembly.
- `ValidationBehavior<,>` is registered, but **validators are never registered** (`AddValidatorsFromAssembly` is absent despite the `FluentValidation.DependencyInjectionExtensions` reference). `IValidator<TRequest>` resolves to an empty set, so all `AbstractValidator`s are effectively dead until validator registration is wired up in `src/Api/Program.cs`.

## Auth

- Clerk issues the JWTs; validated as JWT Bearer (`Clerk:Authority`, audience not validated).
- Class-level `[Authorize]` on most controllers; admin-only controllers use `[Authorize(Roles = "admin")]` (Categories, Colors, Designs, Inventory). `StorageController` and `ClerkWebhookController` have no `[Authorize]`.
- Startup seeds roles: `Admin`, `Owner`, `Moderator`, `Customer`.
- Clerk webhook: `POST /api/webhooks/clerk` (note: **not** under `api/v1`). Svix-verified, then fire-and-forget via `Task.Run` + a fresh DI scope + `mediator.Publish(...)` so the request returns `200` immediately.

## Database & Migrations

- Supabase PostgreSQL via Npgsql with `EnableDynamicJson()`.
- On startup `src/Api/Program.cs` runs `Database.MigrateAsync()` then `DbInitializer.SeedAsync()` (roles) — migrations auto-apply, no manual `dotnet ef database update` needed.
- Add a migration: `dotnet ef migrations add <Name> --project src/Infrastructure --startup-project src/Api` (DbContext lives in Infrastructure; host/startup is Api; no design-time factory). `dotnet ef` 10.x must be installed globally — there is no tool manifest.
- Soft delete: any entity with `DateTimeOffset? DeletedAt` gets an automatic global query filter in `ApplicationDbContext.OnModelCreating` (dynamic reflection loop). Per-entity configs live in `src/Infrastructure/Persistence/Configurations/*.cs`.
- `CreatedAt`/`UpdatedAt` are always `DateTimeOffset.UtcNow`; table names are snake_case plural (`users`, `categories`, `user_sessions`).

## IUserContext

- `IUserContext.GetUserId()` resolves the user row with a **synchronous** `.GetAwaiter().GetResult()` DB call (sync-over-async) and is injected into most handlers. Prefer `GetClerkUserId()`/`GetUserEmail()` when you only need claim data and want to avoid the blocking DB hit.

## Dead / Inactive Code (do not assume it is wired)

- `IPasswordHasher`/`PasswordHasher`, `ISha256HashingService`/`Sha256HashingService`, and `ITokenService`/`TokenService` exist, but their DI registrations are commented out in `Program.cs` and nothing in Application uses them (Clerk handles auth).

## External Services

- Clerk Sync — `IClerkSyncService` (typed `HttpClient`) syncs user data back to Clerk.
- Azure Communication Services — email via `AzureEmailService` (`AzureCommunicationServices` config).
- S3-compatible storage — signed upload URLs and deletes via `IStorageService`/`StorageService` (AWS SDK, path-style, `Storage:*` config).

## CORS & Routing

- CORS origins are hardcoded in `src/Api/Program.cs` (`http://localhost:3000` + a dev-tunnel URL); update there for new origins.
- All app routes are manually prefixed `api/v1/...` (no versioning middleware). `/` redirects to `/swagger`; Swagger UI is only enabled in Development.
