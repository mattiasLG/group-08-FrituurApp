
using FrituurApp.Inventory.Domain.Items.ValueObjects;
using FrituurApp.Inventory.Domain.Items.DomainExceptions;

namespace FrituurApp.Inventory.Domain.Tests.Items;

public class StockQuantityTests
{
    [Fact]
    public void Create_WithValidAmount_ShouldReturnStockQuantity()
    {
        var stock = StockQuantity.Create(10);

        Assert.Equal(10, stock.Amount);
    }

    [Fact]
    public void Create_WithNegativeAmount_ShouldThrowException()
    {
        Assert.Throws<InvalidItemStockAmountException>(
            () => StockQuantity.Create(-1)
        );
    }

    [Fact]
    public void Increase_ShouldAddAmount()
    {
        var stock = StockQuantity.Create(10);

        var result = stock.Increase(5);

        Assert.Equal(15, result.Amount);
    }

    [Fact]
    public void Decrease_ShouldSubtractAmount()
    {
        var stock = StockQuantity.Create(10);

        var result = stock.Decrease(3);

        Assert.Equal(7, result.Amount);
    }

    [Fact]
    public void Decrease_BelowZero_ShouldThrowException()
    {
        var stock = StockQuantity.Create(5);

        Assert.Throws<InvalidItemStockAmountException>(
            () => stock.Decrease(6)
        );
    }
}
