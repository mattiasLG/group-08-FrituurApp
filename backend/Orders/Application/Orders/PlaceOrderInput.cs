using FrituurApp.Orders.Domain.Orders;

namespace FrituurApp.Orders.Application.Orders;

public sealed record PlaceOrderInput(
    string CustomerName,
    string CustomerEmail,
    OrderType OrderType,
    string? DeliveryAddress,
    DateTime? RequestedPickupTime,
    IReadOnlyList<PlaceOrderLineInput> Items
);
