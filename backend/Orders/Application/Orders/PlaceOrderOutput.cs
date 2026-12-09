namespace FrituurApp.Orders.Application.Orders;

public sealed record PlaceOrderOutput(
    Guid OrderId,
    decimal TotalCost,
    string Status
);
