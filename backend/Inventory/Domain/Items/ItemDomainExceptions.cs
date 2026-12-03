using FrituurApp.Inventory.Domain.Items.ValueObjects;
using FrituurApp.Shared.Domain;

namespace FrituurApp.Inventory.Domain.Items.DomainExceptions;

public static class ItemEventAsserts
{
    
    public static void EnsureLocalizedTextIsCorrect(IReadOnlyDictionary<Language, string> text)
    {
        ArgumentNullException.ThrowIfNull(text);

        List<Language> missingLanguages = Enum.GetValues<Language>()
            .Except(text.Keys)
            .ToList();

        if (missingLanguages.Count > 0)
        {
            throw new InvalidLocalizedTextException(missingLanguages);
        }
    }
}

public sealed class InsufficientStockException(Guid itemId, int requested, int available) : ItemDomainException($"Item {itemId}: requested {requested} but only {available} in stock.")
{
}

public class ItemDomainException(string message) : DomainException(message)
{
}

public sealed class EmptyItemNameDomainException: DomainException
{
    public EmptyItemNameDomainException() : base("Empty Item name Has been passed"){}
}

public sealed class EmptyItemDescriptionDomainException: DomainException
{
    public EmptyItemDescriptionDomainException() : base("Empty Description name Has been passed"){}
}

public sealed class EmptyItemNameIngredientsListException: DomainException
{
    public EmptyItemNameIngredientsListException() : base("Empty list of Item Ingredients Has been passed"){}
}

public sealed class InvalidItemPriceException: DomainException
{
    public InvalidItemPriceException() : base("Negative price has been passed"){}
}

public sealed class InvalidItemStockAmountException: DomainException
{
    public InvalidItemStockAmountException() : base("Negative stock has been passed"){}
}

public sealed class InvalidItemChangedAmountException: DomainException
{
    public InvalidItemChangedAmountException() : base("Stock cannot be changed to under zero"){}
}

public sealed class InvalidItemMinimumStockAmountException: DomainException
{
    public InvalidItemMinimumStockAmountException() : base("Negative minimum stock has been passed"){}
}

public sealed class InvalidLocalizedTextException(List<Language> missingLanguages) : DomainException($"Missing localized text for: {string.Join(", ", missingLanguages)}")
{
}

public sealed class InvalidItemAllergensChoiceException: DomainException
{
    public InvalidItemAllergensChoiceException(string choice): base($"Invalid allergen choice was given: {choice}"){}
}

public sealed class EmptyItemAllergensList: DomainException
{
    public EmptyItemAllergensList() : base("Empty allergens list has been passed"){}
}