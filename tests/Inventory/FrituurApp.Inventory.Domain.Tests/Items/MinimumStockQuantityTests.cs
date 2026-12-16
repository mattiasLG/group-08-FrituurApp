
using FrituurApp.Inventory.Domain.Items.DomainExceptions;
using FrituurApp.Inventory.Domain.Items.ValueObjects;

namespace FrituurApp.Inventory.Domain.Tests.Items;

public class MinimumStockQuantityTests
{
    [Fact]
    public void Create_WithDefaultValue_ShouldReturnFive()
    {
        var minimumStock = MinimumStockQuantity.Create();

        Assert.Equal(5, minimumStock.Amount);
    }

    [Fact]
    public void Create_WithZero_ShouldSucceed()
    {
        var minimumStock = MinimumStockQuantity.Create(0);

        Assert.Equal(0, minimumStock.Amount);
    }

    [Fact]
    public void Create_WithPositiveValue_ShouldSucceed()
    {
        var minimumStock = MinimumStockQuantity.Create(10);

        Assert.Equal(10, minimumStock.Amount);
    }

    [Fact]
    public void Create_WithNegativeValue_ShouldThrowCorrectException()
    {
        Assert.Throws<InvalidItemMinimumStockAmountException>(
            () => MinimumStockQuantity.Create(-1)
        );
    }
}
