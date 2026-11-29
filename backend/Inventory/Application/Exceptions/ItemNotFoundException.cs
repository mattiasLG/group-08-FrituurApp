namespace FrituurApp.Inventory.Application.Exceptions;

public sealed class ItemNotFoundException : Exception
{
    public Guid ItemId { get; }

    public ItemNotFoundException(Guid itemId)
        : base($"Item {itemId} was not found.")
    {
        ItemId = itemId;
    }
}