using FrituurApp.Backend.Tests.TestDoubles;
using FrituurApp.Inventory.Infrastructure.Persistence.EntityFramework.Configuration.Vendors;
using FrituurApp.Orders.Infrastructure.Persistence.EntityFramework.Configuration;
using FrituurApp.Payments.Infrastructure.Persistence.EntityFramework.Configuration;
using FrituurApp.Tickets.Infrastructure.Persistence.EntityFramework.Configuration;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Metadata;
using Microsoft.Extensions.DependencyInjection;

namespace FrituurApp.Backend.Tests;

/// <summary>
/// The read side (QueryDbContext) has no migrations of its own: it must only use
/// tables and columns that the write side (DomainDbContext) creates.
/// </summary>
public sealed class QueryModelMappingTests
{
    [Fact]
    public void InventoryQueryModelMatchesTheDomainTables()
    {
        using ServiceProvider services = new ServiceCollection().BuildServiceProvider();
        using PostgresDomainDbContext domain = new(services, TestConfiguration.Create());
        using PostgresQueryDbContext query = new(TestConfiguration.Create());

        AssertQueryMatchesDomain(domain, query);
    }

    [Fact]
    public void OrdersQueryModelMatchesTheDomainTables()
    {
        using OrdersDbContext domain = new(Options<OrdersDbContext>());
        using OrdersQueryDbContext query = new(Options<OrdersQueryDbContext>());

        AssertQueryMatchesDomain(domain, query);
    }

    [Fact]
    public void PaymentsQueryModelMatchesTheDomainTables()
    {
        using PaymentsDbContext domain = new(Options<PaymentsDbContext>());
        using PaymentsQueryDbContext query = new(Options<PaymentsQueryDbContext>());

        AssertQueryMatchesDomain(domain, query);
    }

    [Fact]
    public void TicketsQueryModelMatchesTheDomainTables()
    {
        using TicketsDbContext domain = new(Options<TicketsDbContext>());
        using TicketsQueryDbContext query = new(Options<TicketsQueryDbContext>());

        AssertQueryMatchesDomain(domain, query);
    }

    private static void AssertQueryMatchesDomain(DbContext domain, DbContext query)
    {
        IRelationalModel domainModel = RelationalModel(domain);
        IRelationalModel queryModel = RelationalModel(query);

        Assert.NotEmpty(queryModel.Tables);

        foreach (ITable queryTable in queryModel.Tables)
        {
            ITable? domainTable = domainModel.FindTable(queryTable.Name, queryTable.Schema);
            Assert.True(domainTable is not null, $"Table {queryTable.Schema}.{queryTable.Name} does not exist on the write side.");

            foreach (IColumn queryColumn in queryTable.Columns)
            {
                IColumn? domainColumn = domainTable.FindColumn(queryColumn.Name);
                Assert.True(domainColumn is not null,
                    $"Column {queryTable.Name}.{queryColumn.Name} does not exist on the write side.");
                Assert.True(domainColumn.StoreType == queryColumn.StoreType,
                    $"Column {queryTable.Name}.{queryColumn.Name} is {queryColumn.StoreType} on the read side " +
                    $"but {domainColumn.StoreType} on the write side.");
            }
        }
    }

    private static IRelationalModel RelationalModel(DbContext context) =>
        context.GetService<IDesignTimeModel>().Model.GetRelationalModel();

    private static DbContextOptions<TContext> Options<TContext>() where TContext : DbContext =>
        new DbContextOptionsBuilder<TContext>().UseNpgsql(TestConfiguration.ConnectionString).Options;
}
