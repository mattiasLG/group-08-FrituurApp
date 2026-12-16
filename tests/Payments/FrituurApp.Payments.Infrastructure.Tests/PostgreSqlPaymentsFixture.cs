using FrituurApp.Payments.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using Testcontainers.PostgreSql;

namespace FrituurApp.Payments.Infrastructure.Tests;

public sealed class PostgreSqlPaymentsFixture : IAsyncLifetime
{
    private readonly PostgreSqlContainer _postgres = new PostgreSqlBuilder()
        .WithImage("postgres:16-alpine")
        .WithDatabase("payments_tests")
        .WithUsername("payments_test")
        .WithPassword("payments_test_password")
        .Build();

    public string ConnectionString => _postgres.GetConnectionString();

    public async Task InitializeAsync()
    {
        await _postgres.StartAsync();
        await using var dbContext = CreateDbContext();
        await dbContext.Database.MigrateAsync();
    }

    public PaymentsDbContext CreateDbContext()
    {
        var options = new DbContextOptionsBuilder<PaymentsDbContext>()
            .UseNpgsql(ConnectionString, npgsql => npgsql.MigrationsHistoryTable(
                "__EFMigrationsHistory", PaymentsDbContext.Schema))
            .Options;
        return new PaymentsDbContext(options);
    }

    public async Task DisposeAsync() => await _postgres.DisposeAsync();
}

[CollectionDefinition(Name)]
public sealed class PostgreSqlPaymentsCollection : ICollectionFixture<PostgreSqlPaymentsFixture>
{
    public const string Name = "PostgreSQL Payments integration collection";
}
