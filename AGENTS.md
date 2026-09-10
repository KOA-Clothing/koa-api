# AGENTS.md

## Build & Run

```bash
dotnet build Api/Api.csproj    # only Api project needed (references all others)
dotnet run --project Api       # starts on http://localhost:5261 (dev profile)
```

No test projects exist. No CI/CD pipelines. No `.editorconfig` or `global.json`.

## Architecture

Clean Architecture — four projects, strict dependency flow:

```
Api → Application → Domain
Api → Infrastructure → Domain
Application → Infrastructure (for repository/service references)
```

- **Api** — ASP.NET Core Web API (entrypoint, controllers, DI wiring)
- **Application** — CQRS commands/queries via MediatR + FluentValidation
- **Domain** — Entities, interfaces, behaviors, enums
- **Infrastructure** — EF Core (PostgreSQL), Clerk webhook, repos, email, storage

## CQRS Pattern (every feature follows this)

```
Controller → IMediator.Send(Command/Query) → Handler → returns Result<T>
controller calls result.ToActionResult() to map to HTTP response
```

- Commands/queries live in `Application/{Feature}/Commands/` or `Queries/`
- Handlers return `Domain.Behaviors.Result<T>` — never raw HTTP responses
- `Api.Extensions.ResultExtension.ToActionResult()` maps `Result<T>` error codes to HTTP status codes
- FluentValidation validators registered via `ValidationBehavior<TRequest, TResponse>` pipeline behavior

## Error Handling

- Error codes defined in `Domain.Behaviors.ErrorCodes` (string constants)
- HTTP status mapping in `Api.Extensions.ResultExtension`
- All handlers return `Result<T>.Success(data)` or `Result<T>.Failure(error, errorCode)`

## Entity Conventions

- Data annotations (`[Table]`, `[Column]`, `[Key]`, `[Required]`, `[StringLength]`)
- Soft-delete via `DateTimeOffset? DeletedAt` — auto-filtered by `ApplicationDbContext.OnModelCreating`
- `CreatedAt`/`UpdatedAt` always `DateTimeOffset.UtcNow`
- Table names: snake_case plural (`users`, `categories`, `user_sessions`)

## Auth

- **Clerk** for authentication — JWT Bearer via `Microsoft.AspNetCore.Authentication.JwtBearer`
- Clerk webhook at `POST /api/webhooks/clerk` — verified with Svix, fire-and-forget to MediatR notification handlers
- `IUserContext` extracts current user from JWT claims (clerk ID, email, IP)
- `[Authorize]` on most endpoints; `[Authorize(Roles = "admin")]` on admin-only

## Database

- **Supabase PostgreSQL** via `Npgsql.EntityFrameworkCore.PostgreSQL`
- Connection string in `Api/appsettings.json` → `ConnectionStrings:SupabaseDBConnection`
- EF Core migrations in `Infrastructure/Migrations/`
- `DbInitializer.SeedAsync()` seeds roles on startup (Admin, Owner, Moderator, Customer)
- Npgsql `EnableDynamicJson()` enabled for JSON column support
- `ApplicationDbContext` auto-applies soft-delete query filters on any entity with `DeletedAt`

## MediatR Registration

Assembly-scanned per handler type in `Api/Program.cs` — new handlers are auto-discovered but each domain assembly must be explicitly registered:
```csharp
builder.Services.AddMediatR(cfg => cfg.RegisterServicesFromAssembly(typeof(SomeHandler).Assembly));
```

## External Services

- **Clerk Sync** — `IClerkSyncService` / `ClerkSyncService` (HttpClient-based, for syncing user data back to Clerk)
- **Azure Communication Services** — email sending via `AzureEmailService`
- **Supabase Storage** — image uploads via `ISupabaseStorageService`, bucket: `koa-images`

## CORS

Allowed origins hardcoded in `Api/Program.cs`: `http://localhost:3000` and a dev tunnel URL. Update there when adding new origins.

## API Versioning

All routes prefixed `api/v1/` — manual prefix, no versioning middleware.

## Key Gotchas

- `UserContext.GetUserId()` calls `.GetAwaiter().GetResult()` synchronously — avoid in async-heavy paths
- Category commands (Delete, Update) folders exist in `.csproj` but are empty — no implementation yet
- `appsettings.json` contains secrets (Clerk keys, DB password, Supabase keys) — this repo likely needs env vars or user-secrets before production
