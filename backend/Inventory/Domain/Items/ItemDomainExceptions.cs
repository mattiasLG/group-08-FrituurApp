using FrituurApp.Inventory.Domain.Items.ValueObjects;
using FrituurApp.Shared.Domain;

namespace FrituurApp.Inventory.Domain.Items.DomainExceptions;

public static class ItemAsserts
{
    public static void EnsureStockDoesNotGoNegetive(int amount, int toChange)
    {
        BaseDomainAsserts.EnsureNotNegative<InsufficientStockException>(amount - toChange);
    }

    public static void EnsureReservingStockDoesNotGoNegetive(StockQuantity stock, StockQuantity reserved, int toReserve)
    {
        BaseDomainAsserts.EnsureNotNegative<InsufficientStockToReserve>(stock.Amount - reserved.Amount - toReserve);
    }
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

public sealed class InsufficientStockException : ItemDomainException
{
    public InsufficientStockException(ItemId itemId, int requested, int available)
    : base($"Item {itemId}: requested {requested} but only {available} in stock.")
    {
    }

    public InsufficientStockException()
    : base($"Insufficient stock")
    {
    }
}

public sealed class InsufficientStockToReserve : ItemDomainException
{
    public InsufficientStockToReserve() : base("Insufficient stock available to reserve.") { }
}
