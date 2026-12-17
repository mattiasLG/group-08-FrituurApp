using FrituurApp.Orders.Infrastructure.Persistence.EntityFramework.Configuration.Vendors;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Testcontainers.PostgreSql;
using FrituurApp.Shared.Infrastructure.Persistence.EntityFramework.Interceptors;
using FrituurApp.Shared.Domain.DomainEvents;
using Microsoft.Extensions.Logging;

namespace FrituurApp.Orders.Infrastructure.Tests;

public sealed class PostgreSqlOrdersFixture : IAsyncLifetime
{
    private readonly PostgreSqlContainer _postgres = new PostgreSqlBuilder()
        .WithImage("postgres:16-alpine")
        .WithDatabase("orders_tests")
        .WithUsername("orders_test")
        .WithPassword("orders_test_password")
        .Build();

    public string ConnectionString => _postgres.GetConnectionString();

    private IConfiguration Configuration(string schema)
    {
        var connectionString = ConnectionString + $";Search Path={schema}";
        return new ConfigurationBuilder().AddInMemoryCollection(new Dictionary<string, string?>
        {
            ["Orders:Database:ConnectionString"] = connectionString,
            ["Orders:Database:Username"] = "orders_test",
            ["Orders:Database:Password"] = "orders_test_password"
        }).Build();
    }

    public async Task InitializeAsync()
    {
        await _postgres.StartAsync();
        await using var connection = new Npgsql.NpgsqlConnection(ConnectionString);
        await connection.OpenAsync();
        await using var command = connection.CreateCommand();
        command.CommandText = "CREATE SCHEMA IF NOT EXISTS orders_domain; CREATE SCHEMA IF NOT EXISTS orders_query;";
        await command.ExecuteNonQueryAsync();

        // EnsureCreated is database-wide, so create the query model before applying
        // the domain migrations to their separate schema.
        await using var queryContext = new PostgresQueryDbContext(Configuration("orders_query"));
        await queryContext.Database.EnsureCreatedAsync();

        using var services = new ServiceCollection()
            .AddLogging()
            .BuildServiceProvider();

        var publisher = new TestDomainEventPublisher();
        var logger = services.GetRequiredService<ILogger<PublishDomainEventsInterceptor>>();
        var interceptor = new PublishDomainEventsInterceptor(publisher, logger);

        await using var domainContext = new PostgresDomainDbContext(interceptor, Configuration("orders_domain"));
        await domainContext.Database.MigrateAsync();
    }

    public async Task DisposeAsync() => await _postgres.DisposeAsync();
}

[CollectionDefinition(Name)]
public sealed class PostgreSqlOrdersCollection : ICollectionFixture<PostgreSqlOrdersFixture>
{
    public const string Name = "PostgreSQL Orders integration collection";
}
