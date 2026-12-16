using FrituurApp.Payments.Infrastructure.Persistence;
using FrituurApp.Payments.Infrastructure.Persistence.Configuration;
using FrituurApp.Payments.Infrastructure.Persistence.Configuration.Vendors;
using FrituurApp.Payments.Infrastructure.Persistence.Repositories;
using FrituurApp.Payments.Domain.Repositories;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging.Abstractions;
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
        await using var dbContext = CreateDomainDbContext();
        await dbContext.Database.MigrateAsync();
    }

    public PaymentsDomainDbContext CreateDomainDbContext()
    {
        return new PostgresDomainDbContext(new ServiceCollection().BuildServiceProvider(), Configuration());
    }

    public PaymentsQueryDbContext CreateQueryDbContext() =>
        new PostgresQueryDbContext(Configuration());

    public PaymentsUnitOfWork CreateUnitOfWork(PaymentsDomainDbContext context)
    {
        var unitOfWork = new PaymentsUnitOfWork(context, NullLogger<PaymentsUnitOfWork>.Instance);
        IPaymentRepository repository = new PaymentRepository(context);
        unitOfWork.RegisterRepository(repository);
        return unitOfWork;
    }

    private IConfiguration Configuration() =>
        new ConfigurationBuilder()
            .AddInMemoryCollection(new Dictionary<string, string?>
            {
                ["Payments:Database:ConnectionString"] = ConnectionString
            })
            .Build();

    public async Task DisposeAsync() => await _postgres.DisposeAsync();
}

[CollectionDefinition(Name)]
public sealed class PostgreSqlPaymentsCollection : ICollectionFixture<PostgreSqlPaymentsFixture>
{
    public const string Name = "PostgreSQL Payments integration collection";
}
