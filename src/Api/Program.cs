using Amazon.S3;
using Api.Health;
using Application.Users.Events.CreateUser;
using Domain.Behaviors;
using Domain.Configurations;
using Domain.Interfaces;
using Domain.Interfaces.Clerk;
using Domain.Interfaces.Repositories;
using FluentValidation;
using Infrastructure.BackgroundJobs;
using Infrastructure.Clerk;
using Infrastructure.Health;
using Infrastructure.Persistence;
using Infrastructure.Repositories;
using Infrastructure.Services;
using MediatR;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Diagnostics.HealthChecks;
using Microsoft.AspNetCore.HttpOverrides;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi;
using Npgsql;
using System.Security.Claims;

var builder = WebApplication.CreateBuilder(args);

var connectionString = builder.Configuration.GetConnectionString("DefaultDbConnection");

// Build Npgsql Data Source with Dynamic JSON enabled
var dataSourceBuilder = new NpgsqlDataSourceBuilder(connectionString);
dataSourceBuilder.EnableDynamicJson();
var dataSource = dataSourceBuilder.Build();

builder.Services.AddDbContext<ApplicationDbContext>(options => options.UseNpgsql(dataSource));

// Typed client used by the Clerk readiness probe.
builder.Services.AddHttpClient<ClerkHealthCheck>(client =>
{
    client.BaseAddress = new Uri("https://api.clerk.com/v1/");
    client.Timeout = TimeSpan.FromSeconds(5);
});

// AWS S3 configuration
var serviceUrl = builder.Configuration["Storage:ServiceUrl"];
var accessKey = builder.Configuration["Storage:AccessKey"];
var secretKey = builder.Configuration["Storage:SecretKey"];

var s3Config = new AmazonS3Config
{
    ServiceURL = serviceUrl,
    ForcePathStyle = true,
    Timeout = TimeSpan.FromSeconds(3)
};

builder.Services.AddSingleton<IAmazonS3>(new AmazonS3Client(accessKey, secretKey, s3Config));

// In-memory cache backs the Clerk health-check result.
builder.Services.AddMemoryCache();

// Health checks: liveness is handled by the zero-predicate route below.
// Readiness validates the database and external dependencies.
builder.Services.AddHealthChecks()
    .AddDbContextCheck<ApplicationDbContext>(
        name: "database",
        tags: new[] { "ready", "db" })
    .AddCheck<ClerkHealthCheck>(
        name: "clerk",
        tags: new[] { "ready", "external" })
    .AddCheck<S3HealthCheck>(
        name: "s3",
        tags: new[] { "ready", "external" },
        timeout: TimeSpan.FromSeconds(5));

// Azure Communication Services Email configuration
builder.Services.Configure<AzureEmailSettings>(
    builder.Configuration.GetSection("AzureCommunicationServices"));

// Get JWT configs
builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.Authority = builder.Configuration["Clerk:Authority"];
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidateAudience = false,
            ValidateLifetime = true,
            ValidateIssuerSigningKey = true,

            RoleClaimType = ClaimTypes.Role,
            NameClaimType = ClaimTypes.NameIdentifier
        };
    });

builder.Services.AddAuthorization();
builder.Services.AddControllers();
builder.Services.AddHttpContextAccessor();

// Configure Clerk Webhook Dispatcher
builder.Services.AddSingleton<IClerkWebhookDispatcher, ClerkWebhookDispatcher>();

// Add services
builder.Services.AddScoped<IUserContext, UserContext>();
builder.Services.AddScoped<IEmailService, AzureEmailService>();
builder.Services.AddHttpClient<IClerkSyncService, ClerkSyncService>();
builder.Services.AddScoped<IStorageService, StorageService>();
builder.Services.AddScoped<IHashingService, HashingService>();
builder.Services.AddScoped<IOrderNumberGenerator, OrderNumberGenerator>();
builder.Services.AddScoped<IPaymentService, PaymentService>();
builder.Services.AddScoped<IUnitOfWork, UnitOfWork>();

// Register Repositories
builder.Services.AddScoped<IRoleRepository, RoleRepository>();
builder.Services.AddScoped<IUserRepository, UserRepository>();
builder.Services.AddScoped<IAuditLogRepository, AuditLogRepository>();
builder.Services.AddScoped<IAddressRepository, AddressRepository>();
builder.Services.AddScoped<IPhoneNumberRepository, PhoneNumberRepository>();
builder.Services.AddScoped<IUserSessionRepository, UserSessionRepository>();
builder.Services.AddScoped<ICategoryRepository, CategoryRepository>();
builder.Services.AddScoped<IDesignRepository, DesignRepository>();
builder.Services.AddScoped<IColorRepository, ColorRepository>();
builder.Services.AddScoped<IProductRepository, ProductRepository>();
builder.Services.AddScoped<IProductVariantRepository, ProductVariantRepository>();
builder.Services.AddScoped<IProductImageRepository, ProductImageRepository>();
builder.Services.AddScoped<IInventoryRepository, InventoryRepository>();
builder.Services.AddScoped<ICollectionRepository, CollectionRepository>();
builder.Services.AddScoped<ICatalogueRepository, CatalogueRepository>();
builder.Services.AddScoped<IPaymentRepository, PaymentRepository>();
builder.Services.AddScoped<IOrderRepository, OrderRespository>();

// Releases stock for orders whose payment reservation window has elapsed.
builder.Services.AddHostedService<OrderReservationCleanupService>();

// Add MediatR registration. A single assembly scan discovers all handlers.
builder.Services.AddMediatR(cfg => cfg.RegisterServicesFromAssembly(typeof(Application.Users.Events.CreateUser.CreateUserCommand).Assembly));

// Register Validators
builder.Services.AddValidatorsFromAssembly(typeof(CreateUserCommand).Assembly);
builder.Services.AddTransient(typeof(IPipelineBehavior<,>), typeof(ValidationBehavior<,>));

builder.Services.AddControllers();

// Configure Swashbuckle Swagger document and JWT security definition
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new OpenApiInfo { Title = "KOA API", Version = "v1" });
    c.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
    {
        Name = "Authorization",
        Type = SecuritySchemeType.Http,
        Scheme = "Bearer",
        BearerFormat = "JWT",
        In = ParameterLocation.Header,
        Description = "JWT Authorization header using the Bearer scheme. Example: \"Bearer {token}\""
    });
    c.AddSecurityRequirement(document => new OpenApiSecurityRequirement
    {
        {
            new OpenApiSecuritySchemeReference("Bearer", document),
            new List<string>()
        }
    });
});

// CORS policy
var allowNextJsOrigin = "_allowNextJsOrigin";
var rawOrigins = builder.Configuration["AllowedCorsOrigins"] ?? string.Empty;
var allowedOrigins = rawOrigins
    .Split(',', StringSplitOptions.RemoveEmptyEntries)
    .Select(o => o.Trim().TrimEnd('/'))
    .ToArray();

var allowVercelPreviews = builder.Configuration.GetValue<bool>("AllowVercelPreviewDomains");

Console.WriteLine($"[CORS INIT] Allowed Origins: {(allowedOrigins.Any() ? string.Join(", ", allowedOrigins) : "NONE")}");
Console.WriteLine($"[CORS INIT] Allow Vercel Previews: {allowVercelPreviews}");

builder.Services.AddCors(options =>
{
    options.AddPolicy(name: allowNextJsOrigin,
        policy =>
        {
            policy.AllowAnyHeader()
                  .AllowAnyMethod()
                  .AllowCredentials(); // Mandatory for Clerk Bearer tokens

            // 3. Use a single, unified origin evaluator 
            policy.SetIsOriginAllowed(origin =>
            {
                var cleanOrigin = origin.TrimEnd('/');

                // Check exact matches (e.g., http://localhost:3000)
                if (allowedOrigins.Contains(cleanOrigin, StringComparer.OrdinalIgnoreCase))
                {
                    return true;
                }

                // Check dynamic Vercel previews
                if (allowVercelPreviews && Uri.TryCreate(cleanOrigin, UriKind.Absolute, out var uri))
                {
                    return uri.Host.EndsWith(".vercel.app");
                }

                return false;
            });
        });
});

builder.Services.Configure<ForwardedHeadersOptions>(options =>
{
    options.ForwardedHeaders = ForwardedHeaders.XForwardedFor | ForwardedHeaders.XForwardedProto;
    options.KnownIPNetworks.Clear();
    options.KnownProxies.Clear();
});

var app = builder.Build();

// Apply migrations and seed data
using (var scope = app.Services.CreateScope())
{
    var dbContext = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
    await dbContext.Database.MigrateAsync();
    await DbInitializer.SeedAsync(dbContext);
}

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI(options =>
    {
        options.SwaggerEndpoint("/swagger/v1/swagger.json", "KOA API v1");
        options.EnablePersistAuthorization();
    });
}

app.UseForwardedHeaders();

app.UseCors(allowNextJsOrigin);
app.UseHttpsRedirection();
app.UseAuthentication();
app.UseAuthorization();
app.MapControllers();

// Liveness: proves the ASP.NET process is running without touching dependencies.
app.MapHealthChecks("/health/live", new HealthCheckOptions
{
    Predicate = _ => false
});

// Readiness: validates dependencies tagged as "ready".
app.MapHealthChecks("/health/ready", new HealthCheckOptions
{
    Predicate = check => check.Tags.Contains("ready"),
    ResponseWriter = HealthCheckResponse.WriteResponseAsync
});

app.MapGet("/", context =>
{
    context.Response.Redirect("/swagger/index.html");
    return Task.CompletedTask;
});

app.Run();

// Exposed for WebApplicationFactory-based integration tests.
public partial class Program;
