namespace FrituurApp.Inventory.Domain.Items;

public sealed class EmptyItemDescriptionDomainException: ItemDomainException
{
    public EmptyItemDescriptionDomainException() : base("Empty Description name Has been passed"){}
}
