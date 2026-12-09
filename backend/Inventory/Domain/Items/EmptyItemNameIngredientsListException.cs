namespace FrituurApp.Inventory.Domain.Items;

public sealed class EmptyItemNameIngredientsListException: ItemDomainException
{
    public EmptyItemNameIngredientsListException() : base("Empty list of Item Ingredients Has been passed"){}
}
