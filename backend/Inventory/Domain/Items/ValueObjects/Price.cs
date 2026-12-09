using FrituurApp.Inventory.Domain.Items.DomainExceptions;
using FrituurApp.Shared.Domain;

namespace FrituurApp.Inventory.Domain.Items.ValueObjects;

public sealed record Price(decimal Amount) : ValueObject
{
    public static Price Create(decimal amount)
    {
        BaseDomainAsserts.EnsureNotNegative<InvalidItemPriceException>(amount);

        return new Price(decimal.Round(amount, 2, MidpointRounding.AwayFromZero));
    }

    public static Price Zero => new(0m);
}