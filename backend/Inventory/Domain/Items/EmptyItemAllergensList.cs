namespace FrituurApp.Inventory.Domain.Items;

public sealed class EmptyItemAllergensList: ItemDomainException
{
    public EmptyItemAllergensList() : base("Empty allergens list has been passed"){}
}
