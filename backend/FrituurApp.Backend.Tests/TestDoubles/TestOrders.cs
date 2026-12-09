using FrituurApp.Orders.Domain.Orders;
using FrituurApp.Orders.Domain.Orders.ValueObjects;

namespace FrituurApp.Backend.Tests.TestDoubles;

internal static class TestOrders
{
    public static Order Create() => Order.Create(
        [OrderItem.Create(Guid.NewGuid(), LocalizedText.Create("Frieten"),
            LocalizedText.Create("Grote frieten"), LocalizedText.Create("Aardappelen"),
            Money.Create(3m), 10, 1, [], true)],
        CustomerInformation.Create("Test", "test@example.com"),
        OrderDetails.CreatePickup());
}
