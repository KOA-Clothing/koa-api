using Domain.Entities;
using Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using Npgsql;
using TestSupport.Builders;
using Testcontainers.PostgreSql;

namespace Infrastructure.Tests.Persistence;

/// <summary>
/// Spins up one disposable PostgreSQL instance for the repository tests.
/// The schema is created from the EF Core model, so these tests do not depend
/// on container-local migrations while still exercising real PostgreSQL SQL.
/// </summary>
public sealed class PostgresFixture : IAsyncLifetime
{
    private readonly PostgreSqlContainer _container = new PostgreSqlBuilder("postgres:17-alpine")
        .Build();

    private NpgsqlDataSource _dataSource = null!;

    public async ValueTask InitializeAsync()
    {
        await _container.StartAsync();

        var builder = new NpgsqlDataSourceBuilder(_container.GetConnectionString());
        builder.EnableDynamicJson();
        _dataSource = builder.Build();

        await using var db = CreateContext();
        await db.Database.EnsureCreatedAsync();
    }

    public ApplicationDbContext CreateContext()
    {
        var options = new DbContextOptionsBuilder<ApplicationDbContext>()
            .UseNpgsql(_dataSource)
            .Options;

        return new ApplicationDbContext(options);
    }

    public async ValueTask DisposeAsync()
    {
        if (_dataSource is not null)
        {
            await _dataSource.DisposeAsync();
        }

        await _container.DisposeAsync();
    }
}

[CollectionDefinition(Name, DisableParallelization = true)]
public sealed class PostgresCollection : ICollectionFixture<PostgresFixture>
{
    public const string Name = "postgres";
}

internal static class PostgresTestData
{
    public static async Task<User> SeedUserAsync(ApplicationDbContext db)
    {
        var role = new RoleBuilder()
            .WithName($"role_{Guid.NewGuid():N}")
            .Build();

        var user = new UserBuilder()
            .WithRole(role.Id)
            .Build();

        db.Roles.Add(role);
        db.Users.Add(user);
        await db.SaveChangesAsync();

        return user;
    }
}
