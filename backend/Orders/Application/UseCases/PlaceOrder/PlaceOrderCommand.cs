using FrituurApp.Orders.Domain.Enums;

namespace FrituurApp.Orders.Application.UseCases.PlaceOrder;

public sealed record PlaceOrderCommand(
    string CustomerName,
    string CustomerEmail,
    OrderType OrderType,
    string? DeliveryAddress,
    DateTime? RequestedPickupTime,
    IReadOnlyList<OrderLineCommand> Items);

public sealed record OrderLineCommand(
    Guid InventoryItemId,
    int Quantity);