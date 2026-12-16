using Testcontainers.PostgreSql;

namespace FrituurApp.Accounts.Infrastructure.Tests;

public sealed class PostgreSqlAccountsFixture : IAsyncLifetime
{
    private readonly PostgreSqlContainer _postgres = new PostgreSqlBuilder()
        .WithImage("postgres:16-alpine")
        .WithDatabase("accounts_tests")
        .WithUsername("accounts_test")
        .WithPassword("accounts_test_password")
        .Build();

    public string ConnectionString => _postgres.GetConnectionString();
    public async Task InitializeAsync() => await _postgres.StartAsync();
    public async Task DisposeAsync() => await _postgres.DisposeAsync();
}

[CollectionDefinition(Name)]
public sealed class PostgreSqlAccountsCollection : ICollectionFixture<PostgreSqlAccountsFixture>
{
    public const string Name = "PostgreSQL Accounts integration collection";
}
