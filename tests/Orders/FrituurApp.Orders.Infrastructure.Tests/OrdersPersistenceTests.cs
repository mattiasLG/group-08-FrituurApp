using FrituurApp.Orders.Domain.Orders;
using FrituurApp.Orders.Domain.Orders.ValueObjects;
using FrituurApp.Orders.Application.Contracts.Data;
using FrituurApp.Orders.Infrastructure.Persistence.EntityFramework.Queries;
using FrituurApp.Orders.Infrastructure.Persistence.EntityFramework.Configuration.Vendors;
using FrituurApp.Orders.Infrastructure.Persistence.EntityFramework.Repositories;
using FrituurApp.Shared.Domain.ValueObjects;
using FrituurApp.Shared.Domain.DomainEvents;
using FrituurApp.Shared.Infrastructure.Persistence.EntityFramework.Interceptors;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;

namespace FrituurApp.Orders.Infrastructure.Tests;

[Collection(PostgreSqlOrdersCollection.Name)]
public sealed class OrdersPersistenceTests(PostgreSqlOrdersFixture fixture)
{
    private IConfiguration Configuration(string schema)
    {
        var connectionString = fixture.ConnectionString + $";Search Path={schema}";
        return new ConfigurationBuilder().AddInMemoryCollection(new Dictionary<string, string?>
        {
            ["Orders:Database:ConnectionString"] = connectionString,
            ["Orders:Database:Username"] = "orders_test",
            ["Orders:Database:Password"] = "orders_test_password"
        }).Build();
    }

    private PostgresDomainDbContext CreateDomainContext()
    {
        var services = new ServiceCollection()
            .AddLogging()
            .BuildServiceProvider();

        var publisher = new TestDomainEventPublisher();
        var logger = services.GetRequiredService<ILogger<PublishDomainEventsInterceptor>>();
        var interceptor = new PublishDomainEventsInterceptor(publisher, logger);

        return new PostgresDomainDbContext(interceptor, Configuration("orders_domain"));
    }

    private static Order CreateOrder() => Order.Create(
        [
            OrderItem.Create(Guid.NewGuid(), Price.Create(3.25m), 2),
            OrderItem.Create(Guid.NewGuid(), Price.Create(1.50m), 1)
        ],
        CustomerInformation.Create("Integration Customer", "integration@example.com"),
        OrderDetails.Create(OrderType.Delivery, DateTime.Now.AddHours(2), "Market Street 12"));

    [Fact]
    public async Task DomainModel_MapsOrderToExpectedTableAndJsonbColumns()
    {
        await using var context = CreateDomainContext();

        var entity = context.Model.FindEntityType(typeof(Order));
        Assert.NotNull(entity);
        Assert.Equal("Order", entity.GetTableName());
        Assert.Equal("jsonb", entity.FindProperty(nameof(Order.Items))?.GetColumnType());
        Assert.Equal("jsonb", entity.FindProperty(nameof(Order.Customer))?.GetColumnType());
        Assert.Equal("jsonb", entity.FindProperty(nameof(Order.Details))?.GetColumnType());
    }

    [Fact]
    public async Task QueryModel_MapsOrderDataToOrderTable()
    {
        await using var context = new PostgresQueryDbContext(Configuration("orders_query"));
        var entity = context.Model.FindEntityType(typeof(OrderData));
        Assert.NotNull(entity);
        Assert.Equal("Order", entity.GetTableName());
        Assert.Equal("jsonb", entity.FindProperty("Items")?.GetColumnType());
        Assert.Equal("jsonb", entity.FindProperty("Customer")?.GetColumnType());
        Assert.Equal("jsonb", entity.FindProperty("Details")?.GetColumnType());
    }

    [Fact]
    public async Task OrderQueries_ReturnPersistedReadModel()
    {
        await using var context = new PostgresQueryDbContext(Configuration("orders_query"));
        var expected = new OrderData(
            Guid.NewGuid(),
            [new OrderItemData(Guid.NewGuid(), Guid.NewGuid(), 3.25m, 2, 6.50m)],
            6.50m,
            new CustomerInformationData("Query Customer", "query@example.com"),
            new OrderDetailsData("Pickup", DateTime.Now.AddHours(1), ""),
            "Pending");

        context.Item.Add(expected);
        await context.SaveChangesAsync();

        var all = await new GetAllOrdersQuery(context).Fetch();
        var loaded = Assert.Single(all);
        Assert.Equal(expected.Id, loaded.Id);
        Assert.Equal("Query Customer", loaded.Customer.Name);
        Assert.Equal(6.50m, loaded.Items.Single().LineTotal);

        var byId = await new GetOrderByIdQuery(context).Fetch(expected.Id);
        Assert.Equal(expected.Id, byId.Id);
        Assert.Equal("Pickup", byId.Details.Type);
    }

    [Fact]
    public async Task OrderRepository_SaveAndRead_PersistsAggregate()
    {
        await using var context = CreateDomainContext();
        await context.Database.MigrateAsync();

        var repository = new OrderRepository(context);
        var order = CreateOrder();

        await repository.Save(order);
        var loaded = (await repository.ById(order.Id))
            .OrElseThrow(() => new InvalidOperationException("Persisted order could not be loaded."));

        Assert.Equal(order.Id, loaded.Id);
        Assert.Equal("Integration Customer", loaded.Customer.Name);
        Assert.Equal("integration@example.com", loaded.Customer.Email);
        Assert.Equal(OrderType.Delivery, loaded.Details.Type);
        Assert.Equal("Market Street 12", loaded.Details.DeliveryAddress);
        Assert.Equal(OrderStatusState.Pending, loaded.Status.State);
        Assert.Equal(8m, loaded.TotalCost.Amount);
        Assert.Equal(2, loaded.Items.Count);
        Assert.Equal(3.25m, loaded.Items[0].Price.Amount);
        Assert.Equal(2, loaded.Items[0].Quantity);
    }

    [Fact]
    public async Task OrderRepository_UpdateAndRemove_PersistsChanges()
    {
        await using var context = CreateDomainContext();
        await context.Database.MigrateAsync();

        var repository = new OrderRepository(context);
        var order = CreateOrder();

        await repository.Save(order);

        order.TransitionOrderStatus(OrderStatus.Preparing());
        await repository.Save(order);

        var updated = (await repository.ById(order.Id))
            .OrElseThrow(() => new InvalidOperationException("Updated order could not be loaded."));

        Assert.Equal(OrderStatusState.Preparing, updated.Status.State);

        await repository.Remove(updated);
        Assert.False(await repository.Exists(order.Id));
    }
}