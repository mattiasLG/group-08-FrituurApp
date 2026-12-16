using FrituurApp.Inventory.Domain.Items.DomainExceptions;
using FrituurApp.Inventory.Domain.Items.ValueObjects;

namespace FrituurApp.Inventory.Domain.Tests.Items;

public sealed class StockQuantityBoundaryTests
{
    [Fact]
    public void Decrease_ToExactlyZero_IsAllowed()
    {
        var result = StockQuantity.Create(5).Decrease(5);
        Assert.Equal(0, result.Amount);
    }

    [Fact]
    public void Increase_ByZero_PreservesQuantity()
    {
        var result = StockQuantity.Create(5).Increase(0);
        Assert.Equal(5, result.Amount);
    }

    [Fact]
    public void Decrease_ByNegativeAmount_ThrowsChangedAmountException()
    {
        Assert.Throws<InvalidItemChangedAmountException>(() => StockQuantity.Create(5).Decrease(-1));
    }

    [Fact]
    public void Increase_ByNegativeAmount_ThrowsChangedAmountException()
    {
        Assert.Throws<InvalidItemChangedAmountException>(() => StockQuantity.Create(5).Increase(-1));
    }
}
