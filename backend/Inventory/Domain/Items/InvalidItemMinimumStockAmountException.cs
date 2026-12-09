namespace FrituurApp.Inventory.Domain.Items;

public sealed class InvalidItemMinimumStockAmountException: ItemDomainException
{
    public InvalidItemMinimumStockAmountException() : base("Negative minimum stock has been passed"){}
}
