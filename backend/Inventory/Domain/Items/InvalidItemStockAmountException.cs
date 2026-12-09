namespace FrituurApp.Inventory.Domain.Items;

public sealed class InvalidItemStockAmountException: ItemDomainException
{
    public InvalidItemStockAmountException() : base("Negative stock has been passed"){}
}
