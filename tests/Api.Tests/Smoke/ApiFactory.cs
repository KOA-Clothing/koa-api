using Microsoft.AspNetCore.Mvc.Testing;
using Testcontainers.PostgreSql;

namespace Api.Tests.Smoke;

/// <summary>
/// Starts the real API pipeline against a disposable PostgreSQL instance.
/// Configuration is supplied through environment variables because
/// <c>Program.cs</c> reads the connection string before the host is built,
/// which is too early for <see cref="WebApplicationFactory{TEntryPoint}"/>
/// configuration callbacks to apply.
/// </summary>
public sealed class ApiFactory : WebApplicationFactory<Program>, IAsyncLifetime
{
    private readonly PostgreSqlContainer _database = new PostgreSqlBuilder("postgres:17-alpine")
        .Build();

    private readonly Dictionary<string, string?> _previousEnvironment = new();

    public HttpClient Client { get; private set; } = null!;

    public async ValueTask InitializeAsync()
    {
        await _database.StartAsync();

        SetEnvironmentVariable("ASPNETCORE_ENVIRONMENT", "Development");
        SetEnvironmentVariable("ConnectionStrings__DefaultDbConnection", _database.GetConnectionString());
        SetEnvironmentVariable("Storage__ServiceUrl", "http://localhost:9000");
        SetEnvironmentVariable("Storage__AccessKey", "test-access-key");
        SetEnvironmentVariable("Storage__SecretKey", "test-secret-key");
        SetEnvironmentVariable("Storage__BucketName", "koa-images");
        SetEnvironmentVariable("Clerk__Authority", "https://example.clerk.accounts.dev");
        SetEnvironmentVariable("Clerk__SecretKey", "sk_test_placeholder");
        SetEnvironmentVariable(
            "AzureCommunicationServices__ConnectionString",
            "endpoint=https://example.communication.azure.com/;accesskey=dGVzdA==");

        Client = CreateClient(new WebApplicationFactoryClientOptions
        {
            AllowAutoRedirect = false,
        });
    }

    private void SetEnvironmentVariable(string key, string value)
    {
        _previousEnvironment[key] = Environment.GetEnvironmentVariable(key);
        Environment.SetEnvironmentVariable(key, value);
    }

    public override async ValueTask DisposeAsync()
    {
        try
        {
            Client?.Dispose();
            await base.DisposeAsync();
        }
        finally
        {
            foreach (var (key, value) in _previousEnvironment)
            {
                Environment.SetEnvironmentVariable(key, value);
            }

            await _database.DisposeAsync();
        }
    }
}

[CollectionDefinition(Name, DisableParallelization = true)]
public sealed class ApiCollection : ICollectionFixture<ApiFactory>
{
    public const string Name = "api";
}
