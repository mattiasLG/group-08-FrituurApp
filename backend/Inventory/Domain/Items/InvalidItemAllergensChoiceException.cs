namespace FrituurApp.Inventory.Domain.Items;

public sealed class InvalidItemAllergensChoiceException: ItemDomainException
{
    public InvalidItemAllergensChoiceException(string choice): base($"Invalid allergen choice was given: {choice}"){}
}
