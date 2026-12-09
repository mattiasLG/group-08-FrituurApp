namespace FrituurApp.Orders.Application.Orders;

public sealed record PlaceOrderLineInput(
    Guid InventoryItemId,
    int Quantity
);
