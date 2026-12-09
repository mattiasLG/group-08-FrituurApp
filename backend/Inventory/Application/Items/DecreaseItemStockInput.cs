namespace FrituurApp.Inventory.Application.Items;

public sealed record DecreaseItemStockInput(
    Guid Id,
    int Amount
);
