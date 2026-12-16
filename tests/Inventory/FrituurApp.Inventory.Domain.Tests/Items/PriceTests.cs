
using FrituurApp.Shared.Domain.ValueObjects;
using FrituurApp.Shared.Domain;

namespace FrituurApp.Inventory.Domain.Tests.Items;

public class PriceTests
{
    [Fact]
    public void Create_WithPositiveAmount_ShouldSucceed()
    {
        var price = Price.Create(2.50m);

        Assert.Equal(2.50m, price.Amount);
    }

    [Fact]
    public void Create_WithZero_ShouldSucceed()
    {
        var price = Price.Create(0m);

        Assert.Equal(0m, price.Amount);
    }

    [Fact]
    public void Create_WithNegativeAmount_ShouldThrowException()
    {
        Assert.Throws<InvalidPriceException>(
            () => Price.Create(-1m)
        );
    }

    [Theory]
    [InlineData(1.005, 1.01)]
    [InlineData(2.344, 2.34)]
    [InlineData(3.999, 4.00)]
    public void Create_ShouldRoundToTwoDecimalPlaces(
        decimal amount,
        decimal expected)
    {
        var price = Price.Create(amount);

        Assert.Equal(expected, price.Amount);
    }
}
