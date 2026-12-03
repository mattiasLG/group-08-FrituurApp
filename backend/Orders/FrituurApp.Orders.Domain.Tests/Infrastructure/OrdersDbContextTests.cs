
using FrituurApp.Orders.Domain.Entities;
using FrituurApp.Orders.Infrastructure.Persistence.EntityFramework.Configuration;
using Microsoft.EntityFrameworkCore;

namespace FrituurApp.Orders.Domain.Tests.Infrastructure;

public class OrdersDbContextTests
{
    [Fact]
    public void Model_ShouldContainOrdersAndOrderItemsTables()
    {
        // Arrange
        var options = new DbContextOptionsBuilder<OrdersDbContext>()
            .UseNpgsql(
                "Host=localhost;Database=OrdersTest;Username=test;Password=test")
            .Options;

        using var context = new OrdersDbContext(options);

        // Act
        var model = context.Model;

        var orderEntity = model.FindEntityType(typeof(Order));
        var orderItemEntity = model.FindEntityType(typeof(OrderItem));

        // Assert
        Assert.NotNull(orderEntity);
        Assert.NotNull(orderItemEntity);

        Assert.Equal("Orders", orderEntity.GetTableName());
        Assert.Equal("OrderItems", orderItemEntity.GetTableName());
    }


[Fact]
public void Model_ShouldMapLocalizedTextAndAllergensAsJsonb()
{
    // Arrange
    var options = new DbContextOptionsBuilder<OrdersDbContext>()
        .UseNpgsql(
            "Host=localhost;Database=OrdersTest;Username=test;Password=test")
        .Options;

    using var context = new OrdersDbContext(options);

    // Act
    var model = context.Model;

    var orderItem = model.FindEntityType(typeof(OrderItem));

    Assert.NotNull(orderItem);

    // Assert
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

}
