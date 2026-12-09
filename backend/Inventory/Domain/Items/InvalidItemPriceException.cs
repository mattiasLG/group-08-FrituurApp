namespace FrituurApp.Inventory.Domain.Items;

public sealed class InvalidItemPriceException: ItemDomainException
{
    public InvalidItemPriceException() : base("Negative price has been passed"){}
}
