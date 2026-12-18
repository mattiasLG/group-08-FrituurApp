using FrituurApp.Inventory.Infrastructure.Persistence.EntityFramework.Configuration.Vendors;
using FrituurApp.Shared.Infrastructure.Persistence.EntityFramework.Interceptors;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging.Abstractions;
using Testcontainers.PostgreSql;

namespace FrituurApp.Inventory.Infrastructure.Tests;

public sealed class PostgreSqlInventoryFixture : IAsyncLifetime
{
    private readonly PostgreSqlContainer _postgres = new PostgreSqlBuilder()
        .WithImage("postgres:16-alpine")
        .WithDatabase("inventory_tests")
        .WithUsername("inventory_test")
        .WithPassword("inventory_test_password")
        .Build();

    public string ConnectionString => _postgres.GetConnectionString();

    private IConfiguration Configuration(string schema)
    {
        var connectionString = ConnectionString + $";Search Path={schema}";

        return new ConfigurationBuilder()
            .AddInMemoryCollection(new Dictionary<string, string?>
            {
                ["Inventory:Database:ConnectionString"] = connectionString,
                ["Inventory:Database:Username"] = "inventory_test",
                ["Inventory:Database:Password"] = "inventory_test_password"
            })
            .Build();
    }

    public async Task InitializeAsync()
    {
        await _postgres.StartAsync();

        await using var connection = new Npgsql.NpgsqlConnection(ConnectionString);
        await connection.OpenAsync();

        await using var command = connection.CreateCommand();
        command.CommandText =
            "CREATE SCHEMA IF NOT EXISTS inventory_domain; CREATE SCHEMA IF NOT EXISTS inventory_query;";

        await command.ExecuteNonQueryAsync();

        // Initialize the query schema before applying domain migrations.
        await using var queryContext =
            new PostgresQueryDbContext(Configuration("inventory_query"));

        await queryContext.Database.EnsureCreatedAsync();

        var interceptor = new PublishDomainEventsInterceptor(
            new TestDomainEventPublisher(),
            NullLogger<PublishDomainEventsInterceptor>.Instance);

        await using var domainContext = new PostgresDomainDbContext(
            interceptor,
            Configuration("inventory_domain"));

        await domainContext.Database.MigrateAsync();
    }

    public async Task DisposeAsync()
    {
        await _postgres.DisposeAsync();
    }
}

[CollectionDefinition(Name)]
public sealed class PostgreSqlInventoryCollection
    : ICollectionFixture<PostgreSqlInventoryFixture>
{
    public const string Name = "PostgreSQL Inventory integration collection";
}