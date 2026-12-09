using FrituurApp.Orders.Domain.Repositories;

using FrituurApp.Orders.Domain.Entities;
using FrituurApp.Orders.Domain.Enums;
using FrituurApp.Orders.Domain.ValueObjects;
using FrituurApp.Orders.Infrastructure.Persistence.EntityFramework.Configuration;
using FrituurApp.Orders.Infrastructure.Persistence.EntityFramework.Repositories;
using FrituurApp.Orders.Infrastructure.Persistence.EntityFramework;
using Microsoft.EntityFrameworkCore;

namespace FrituurApp.Orders.Domain.Tests.Infrastructure;

public class OrdersDbContextTests
{
    private const string ConnectionString =
        "Host=localhost;Port=5433;Database=OrdersTest;Username=test;Password=test";

    [Fact]
    public void Model_ShouldContainOrdersAndOrderItemsTables()
    {
        var options = new DbContextOptionsBuilder<OrdersDbContext>()
            .UseNpgsql(ConnectionString)
            .Options;

        using var context = new OrdersDbContext(options);

        var model = context.Model;

        var orderEntity = model.FindEntityType(typeof(Order));
        var orderItemEntity = model.FindEntityType(typeof(OrderItem));

        Assert.NotNull(orderEntity);
        Assert.NotNull(orderItemEntity);

        Assert.Equal("Orders", orderEntity.GetTableName());
        Assert.Equal("OrderItems", orderItemEntity.GetTableName());
    }

    [Fact]
    public void Model_ShouldMapLocalizedTextAndAllergensAsJsonb()
    {
        var options = new DbContextOptionsBuilder<OrdersDbContext>()
            .UseNpgsql(ConnectionString)
            .Options;

        using var context = new OrdersDbContext(options);

        var model = context.Model;
        var orderItem = model.FindEntityType(typeof(OrderItem));

        Assert.NotNull(orderItem);

        Assert.Equal(
            "jsonb",
            orderItem.FindProperty(nameof(OrderItem.Name))?.GetColumnType());

        Assert.Equal(
            "jsonb",
            orderItem.FindProperty(nameof(OrderItem.Description))?.GetColumnType());

        Assert.Equal(
            "jsonb",
            orderItem.FindProperty(nameof(OrderItem.Ingredients))?.GetColumnType());

        Assert.Equal(
            "jsonb",
            orderItem.FindProperty("_allergens")?.GetColumnType());
    }

    [Fact]
    public async Task AddAsync_AndGetByIdAsync_ShouldPersistOrderCorrectly()
    {
        // Arrange
        var options = new DbContextOptionsBuilder<OrdersDbContext>()
            .UseNpgsql(ConnectionString)
            .Options;

        await using (var setupContext = new OrdersDbContext(options))
        {
            await setupContext.Database.EnsureCreatedAsync();
        }

        var inventoryItemId = Guid.NewGuid();

        var orderItem = OrderItem.Create(
            inventoryItemId,
            LocalizedText.Create("Friet", "Fries"),
            LocalizedText.Create("Kleine friet", "Small fries"),
            LocalizedText.Create("Aardappelen", "Potatoes"),
            Money.Create(3.50m),
            stockQuantity: 10,
            quantity: 2,
            allergens: new[] { Allergen.Gluten },
            isCatalogAvailable: true);

        var order = Order.Create(
            new[] { orderItem },
            CustomerInformation.Create(
                "Test Customer",
                "test@example.com"),
            OrderDetails.CreatePickup());

        var orderId = order.Id;

        // Act: save the order
        await using (var writeContext = new OrdersDbContext(options))
        {
            var repository = new EfCoreOrderRepository(writeContext);
            var unitOfWork = new OrdersUnitOfWork(writeContext, repository);
            await unitOfWork.Save<IOrderRepository>(order);
            await unitOfWork.Do();
        }

        // Act: retrieve it using a fresh DbContext
        await using var readContext = new OrdersDbContext(options);

        var readRepository = new EfCoreOrderRepository(readContext);

        var savedOrder = (await readRepository.ById(orderId)).OrElseThrow(() => new InvalidOperationException("Order missing."));

        // Assert
        Assert.NotNull(savedOrder);

        Assert.Equal(orderId, savedOrder.Id);
        Assert.Equal("Test Customer", savedOrder.Customer.Name);
        Assert.Equal("test@example.com", savedOrder.Customer.Email);
        Assert.Equal(7.00m, savedOrder.TotalCost.Amount);
        Assert.Equal(OrderStatus.Pending, savedOrder.Status);

        var savedItem = Assert.Single(savedOrder.Items);

        Assert.Equal(inventoryItemId, savedItem.InventoryItemId);
        Assert.Equal(2, savedItem.Quantity);
        Assert.Equal(3.50m, savedItem.Price.Amount);

        Assert.Equal("Friet", savedItem.Name.Get(Language.Nl));
        Assert.Equal("Fries", savedItem.Name.Get(Language.En));

        Assert.Equal(
            "Kleine friet",
            savedItem.Description.Get(Language.Nl));

        Assert.Equal(
            "Small fries",
            savedItem.Description.Get(Language.En));

        Assert.Equal(
            "Aardappelen",
            savedItem.Ingredients.Get(Language.Nl));

        Assert.Equal(
            "Potatoes",
            savedItem.Ingredients.Get(Language.En));

        Assert.Contains(Allergen.Gluten, savedItem.Allergens);
        Assert.True(savedItem.IsAvailable);
    }
}
