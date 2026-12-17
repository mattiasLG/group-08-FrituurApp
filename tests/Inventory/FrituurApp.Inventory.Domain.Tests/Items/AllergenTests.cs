using FrituurApp.Inventory.Domain.Items.ValueObjects;
using FrituurApp.Inventory.Domain.Items.DomainExceptions;

namespace FrituurApp.Inventory.Domain.Tests.Items;

public class AllergenTests
{
    [Theory]
    [InlineData("Gluten", AllergenChoice.Gluten)]
    [InlineData("Crustaceans", AllergenChoice.Crustaceans)]
    [InlineData("Eggs", AllergenChoice.Eggs)]
    [InlineData("Fish", AllergenChoice.Fish)]
    [InlineData("Peanuts", AllergenChoice.Peanuts)]
    [InlineData("Soybeans", AllergenChoice.Soybeans)]
    [InlineData("Milk", AllergenChoice.Milk)]
    [InlineData("Nuts", AllergenChoice.Nuts)]
    [InlineData("Celery", AllergenChoice.Celery)]
    [InlineData("Mustard", AllergenChoice.Mustard)]
    [InlineData("Sesame", AllergenChoice.Sesame)]
    [InlineData("Sulphites", AllergenChoice.Sulphites)]
    [InlineData("Lupin", AllergenChoice.Lupin)]
    [InlineData("Molluscs", AllergenChoice.Molluscs)]
    public void Create_WithValidChoice_ShouldReturnCorrectAllergen(
        string choice,
        AllergenChoice expected)
    {
        var allergen = Allergen.Create(choice);

        Assert.Equal(expected, allergen.AllergenChoice);
    }

    [Theory]
    [InlineData("Invalid")]
    [InlineData("GlutenFree")]
    [InlineData("")]
    [InlineData("gluten")]
    public void Create_WithInvalidChoice_ShouldThrowException(string choice)
    {
        Assert.Throws<InvalidItemAllergensChoiceException>(
            () => Allergen.Create(choice)
        );
    }
}
