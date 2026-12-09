namespace FrituurApp.Inventory.Domain.Items;

public sealed class EmptyItemNameDomainException: ItemDomainException
{
    public EmptyItemNameDomainException() : base("Empty Item name Has been passed"){}
}
