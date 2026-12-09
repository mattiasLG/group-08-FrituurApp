namespace FrituurApp.Inventory.Domain.Items;

public sealed class InvalidItemChangedAmountException: ItemDomainException
{
    public InvalidItemChangedAmountException() : base("Stock cannot be changed to under zero"){}
}
