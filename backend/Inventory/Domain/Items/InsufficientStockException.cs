namespace FrituurApp.Inventory.Domain.Items;

public sealed class InsufficientStockException(Guid itemId, int requested, int available) : ItemDomainException($"Item {itemId}: requested {requested} but only {available} in stock.")
{
}
