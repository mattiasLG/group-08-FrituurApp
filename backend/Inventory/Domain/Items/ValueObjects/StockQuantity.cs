using FrituurApp.Inventory.Domain.Items.DomainExceptions;
using FrituurApp.Shared.Domain;

namespace FrituurApp.Inventory.Domain.Items.ValueObjects;

public sealed record StockQuantity(int Amount) : ValueObject
{
    public static StockQuantity Create(int value)
    {
        BaseDomainAsserts.EnsureNotNegative<InvalidItemStockAmountException>(value);

        return new StockQuantity(value);
    }

    public StockQuantity Increase(int amount)
    {
        BaseDomainAsserts.EnsureNotNegative<InvalidItemChangedAmountException>(amount);

        return Create(checked(Amount + amount));
    }

    public StockQuantity Decrease(int amount)
    {
        BaseDomainAsserts.EnsureNotNegative<InvalidItemChangedAmountException>(amount);

        ItemAsserts.EnsureStockDoesNotGoNegetive(Amount, amount);
        
        return Create(checked(Amount - amount));
    }
}