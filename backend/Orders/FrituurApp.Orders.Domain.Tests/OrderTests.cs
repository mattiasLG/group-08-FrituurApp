
using FrituurApp.Orders.Domain.Entities;
using FrituurApp.Orders.Domain.Enums;
using FrituurApp.Orders.Domain.Events;
using FrituurApp.Orders.Domain.ValueObjects;

namespace FrituurApp.Orders.Domain.Tests;

public class OrderTests
{
    private static OrderItem CreateTestItem(
        int quantity = 2,
        int stock = 10)
    {
        return OrderItem.Create(
            Guid.NewGuid(),
            LocalizedText.Create("Frieten", "Fries"),
            LocalizedText.Create("Grote frieten", "Large fries"),
            LocalizedText.Create("Aardappelen", "Potatoes"),
            Money.Create(3.50m),
            stock,
            quantity,
            new[] { Allergen.Gluten },
            true
        );
    }

    private static Order CreateTestOrder()
    {
        var items = new[] { CreateTestItem() };

        return Order.Create(
            items,
            CustomerInformation.Create(
                "Test Customer",
                "test@example.com"),
            OrderDetails.CreatePickup()
        );
    }

    [Fact]
    public void CreateOrder_ShouldSetPendingStatus()
    {
        var order = CreateTestOrder();

        Assert.NotEqual(Guid.Empty, order.Id.Value);
        Assert.Equal(OrderStatus.Pending, order.Status);
    }

    [Fact]
    public void CreateOrder_ShouldCalculateTotalCost()
    {
        var items = new[]
        {
            CreateTestItem(quantity: 2),
            CreateTestItem(quantity: 1)
        };

        var order = Order.Create(
            items,
            CustomerInformation.Create(
                "Test Customer",
                "test@example.com"),
            OrderDetails.CreatePickup()
        );

        Assert.Equal(10.50m, order.TotalCost.Amount);
    }

    [Fact]
    public void CreateOrder_WithUnavailableItem_ShouldThrowException()
    {
        var unavailableItem = OrderItem.Create(
            Guid.NewGuid(),
            LocalizedText.Create("Frieten"),
            LocalizedText.Create("Grote frieten"),
            LocalizedText.Create("Aardappelen"),
            Money.Create(3.50m),
            0,
            1,
            Array.Empty<Allergen>(),
            false
        );

        Assert.Throws<InvalidOperationException>(() =>
            Order.Create(
                new[] { unavailableItem },
                CustomerInformation.Create(
                    "Test Customer",
                    "test@example.com"),
                OrderDetails.CreatePickup()
            ));
    }

    [Fact]
    public void SetOrderStatus_ShouldChangeStatus()
    {
        var order = CreateTestOrder();

        order.SetOrderStatus(OrderStatus.Preparing);

        Assert.Equal(OrderStatus.Preparing, order.Status);
    }

    [Fact]
    public void SetOrderStatus_WithInvalidTransition_ShouldThrowException()
    {
        var order = CreateTestOrder();

        Assert.Throws<InvalidOperationException>(() =>
            order.SetOrderStatus(OrderStatus.Done));
    }

    [Fact]
    public void CompleteOrder_ShouldRequestPaymentAndAllowKitchenPreparation()
    {
        var order = CreateTestOrder();

        order.CompleteOrder();

        Assert.Equal(OrderStatus.Pending, order.Status);

        Assert.Contains(
            order.DomainEvents,
            e => e is PaymentRequestedEvent);

        order.SetOrderStatus(OrderStatus.Preparing);
        order.SetOrderStatus(OrderStatus.Done);
        Assert.Equal(OrderStatus.Done, order.Status);
    }


    [Fact]
public void CancelOrder_WhenPending_ShouldSetCancelledStatus()
{
    var order = CreateTestOrder();

    order.SetOrderStatus(OrderStatus.Cancelled);

    Assert.Equal(OrderStatus.Cancelled, order.Status);
}

[Fact]
public void CancelOrder_WhenPreparing_ShouldThrowException()
{
    var order = CreateTestOrder();

    order.SetOrderStatus(OrderStatus.Preparing);

    Assert.Throws<InvalidOperationException>(() =>
        order.SetOrderStatus(OrderStatus.Cancelled));
}

[Fact]
public void CancelledOrder_CannotChangeToPreparing()
{
    var order = CreateTestOrder();

    order.SetOrderStatus(OrderStatus.Cancelled);

    Assert.Throws<InvalidOperationException>(() =>
        order.SetOrderStatus(OrderStatus.Preparing));
}

}
