namespace FrituurApp.Inventory.Application.Items;

public sealed record IncreaseItemStockInput(
    Guid Id,
    int Amount
);
