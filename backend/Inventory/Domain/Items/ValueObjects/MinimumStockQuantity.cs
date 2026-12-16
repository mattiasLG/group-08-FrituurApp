using FrituurApp.Inventory.Domain.Items.DomainExceptions;
using FrituurApp.Shared.Domain;

namespace FrituurApp.Inventory.Domain.Items.ValueObjects;

public sealed record MinimumStockQuantity(int Amount) : ValueObject
{
    public static MinimumStockQuantity Create(int value = 5)
    {
        BaseDomainAsserts.EnsureNotNegative<InvalidItemMinimumStockAmountException>(value);

        return new MinimumStockQuantity(value);
    }
}