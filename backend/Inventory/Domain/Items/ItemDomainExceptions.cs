using FrituurApp.Inventory.Domain.Items.ValueObjects;
using FrituurApp.Shared.Domain;

namespace FrituurApp.Inventory.Domain.Items.DomainExceptions;

public sealed class InsufficientStockException(Guid itemId, int requested, int available) : ItemDomainException($"Item {itemId}: requested {requested} but only {available} in stock.")
{
}

public class ItemDomainException(string message) : DomainException(message)
{
}

public sealed class EmptyItemNameDomainException : ItemDomainException
{
    public EmptyItemNameDomainException() : base("Empty Item name Has been passed") { }
}

public sealed class EmptyItemDescriptionDomainException : ItemDomainException
{
    public EmptyItemDescriptionDomainException() : base("Empty Description name Has been passed") { }
}

public sealed class EmptyItemNameIngredientsListException : ItemDomainException
{
    public EmptyItemNameIngredientsListException() : base("Empty list of Item Ingredients Has been passed") { }
}

public sealed class InvalidItemStockAmountException : ItemDomainException
{
    public InvalidItemStockAmountException() : base("Negative stock has been passed") { }
}

public sealed class InvalidItemChangedAmountException : ItemDomainException
{
    public InvalidItemChangedAmountException() : base("Stock cannot be changed to under zero") { }
}

public sealed class InvalidItemMinimumStockAmountException : ItemDomainException
{
    public InvalidItemMinimumStockAmountException() : base("Negative minimum stock has been passed") { }
}

public sealed class InvalidItemAllergensChoiceException : ItemDomainException
{
    public InvalidItemAllergensChoiceException(string choice) : base($"Invalid allergen choice was given: {choice}") { }
}

public sealed class EmptyItemAllergensList : ItemDomainException
{
    public EmptyItemAllergensList() : base("Empty allergens list has been passed") { }
}
