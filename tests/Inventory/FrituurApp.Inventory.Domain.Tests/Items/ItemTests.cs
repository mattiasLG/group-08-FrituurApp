
using FrituurApp.Inventory.Domain.Enums;
using FrituurApp.Inventory.Domain.Items;
using FrituurApp.Inventory.Domain.Items.DomainExceptions;
using FrituurApp.Inventory.Domain.Items.ValueObjects;
using FrituurApp.Shared.Domain.ValueObjects;

namespace FrituurApp.Inventory.Domain.Tests.Items;

public class ItemTests
{
    private static LocalizedText CreateText(string nl, string en)
    {
        return LocalizedText.Create(
            new Dictionary<Language, string>
            {
                { Language.Nl, nl },
                { Language.En, en }
            }
        );
    }

    private static Item CreateValidItem()
    {
        return Item.Create(
            CreateText("Frikandel", "Frikandel"),
            CreateText("Een gefrituurde snack", "A fried snack"),
            CreateText("Vlees", "Meat"),
            Price.Create(2.50m),
            StockQuantity.Create(10),
            MinimumStockQuantity.Create(2),
            new List<Allergen>
            {
                Allergen.Create("Gluten")
            },
            true
        );
    }

    [Fact]
    public void Create_WithValidData_ShouldCreateItem()
    {
        var item = CreateValidItem();

        Assert.NotEqual(Guid.Empty, item.Id.Value);
        Assert.True(item.IsAvailable);
        Assert.Equal(10, item.StockQuantity.Amount);
    }

    [Fact]
    public void Create_WithEmptyAllergens_ShouldThrowException()
    {
        Assert.Throws<EmptyItemAllergensList>(
            () => Item.Create(
                CreateText("Frikandel", "Frikandel"),
                CreateText("Beschrijving", "Description"),
                CreateText("Vlees", "Meat"),
                Price.Create(2.50m),
                StockQuantity.Create(10),
                MinimumStockQuantity.Create(2),
                new List<Allergen>(),
                true
            )
        );
    }

    [Fact]
    public void Update_Name_ShouldChangeName()
    {
        var item = CreateValidItem();
        var newName = CreateText("Bicky Burger", "Bicky Burger");

        item.Update(name: newName);

        Assert.Equal(newName, item.Name);
    }

    [Fact]
    public void Update_Price_ShouldChangePrice()
    {
        var item = CreateValidItem();
        var newPrice = Price.Create(3.50m);

        item.Update(price: newPrice);

        Assert.Equal(newPrice, item.Price);
    }

    [Fact]
    public void Update_Availability_ShouldChangeAvailability()
    {
        var item = CreateValidItem();

        item.Update(isAvailable: false);

        Assert.False(item.IsAvailable);
    }

    [Fact]
    public void IncreaseStock_ShouldIncreaseQuantity()
    {
        var item = CreateValidItem();

        item.IncreaseStock(5);

        Assert.Equal(15, item.StockQuantity.Amount);
    }

    [Fact]
    public void DecreaseStock_ShouldDecreaseQuantity()
    {
        var item = CreateValidItem();

        item.DecreaseStock(3);

        Assert.Equal(7, item.StockQuantity.Amount);
    }

    [Fact]
    public void DecreaseStock_BelowZero_ShouldThrowException()
    {
        var item = CreateValidItem();

        Assert.Throws<InvalidItemStockAmountException>(
            () => item.DecreaseStock(11)
        );
    }

    [Fact]
    public void Update_Allergens_ShouldReplaceAllergens()
    {
        var item = CreateValidItem();
        var newAllergens = new List<Allergen>
        {
            Allergen.Create("Milk")
        };

        item.Update(allergens: newAllergens);

        Assert.Equal(newAllergens, item.Allergens);
    }

    [Fact]
    public void Update_WithEmptyAllergens_ShouldThrowException()
    {
        var item = CreateValidItem();

        Assert.Throws<EmptyItemAllergensList>(
            () => item.Update(allergens: new List<Allergen>())
        );
    }


    [Fact]
    public void Update_Ingredients_ShouldChangeIngredients()
    {
        var item = CreateValidItem();

        var newIngredients = CreateText(
            "Kip en kruiden",
            "Chicken and herbs"
        );

        item.Update(ingredients: newIngredients);

        Assert.Equal(newIngredients, item.Ingredients);
    }

    [Fact]
public void Update_Name_ShouldPreserveOtherProperties()
{
    // Arrange
    var item = CreateValidItem();

    var originalDescription = item.Description;
    var originalIngredients = item.Ingredients;
    var originalPrice = item.Price;
    var originalStock = item.StockQuantity;
    var originalMinimumStock = item.MinimumStockQuantity;
    var originalAllergens = item.Allergens.ToList();
    var originalAvailability = item.IsAvailable;

    var newName = CreateText("Bicky Burger", "Bicky Burger");

    // Act
    item.Update(name: newName);

    // Assert
    Assert.Equal(newName, item.Name);
    Assert.Equal(originalDescription, item.Description);
    Assert.Equal(originalIngredients, item.Ingredients);
    Assert.Equal(originalPrice, item.Price);
    Assert.Equal(originalStock, item.StockQuantity);
    Assert.Equal(originalMinimumStock, item.MinimumStockQuantity);
    Assert.Equal(originalAllergens, item.Allergens);
    Assert.Equal(originalAvailability, item.IsAvailable);
}

}