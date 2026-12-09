using FrituurApp.Inventory.Domain.Items;
using FrituurApp.Inventory.Domain.Items.ValueObjects;

namespace FrituurApp.Backend.Tests.TestDoubles;

internal static class TestItems
{
    public static LocalizedText Text(string text) => LocalizedText.Create(
        new Dictionary<Language, string> { [Language.Nl] = text, [Language.En] = text });

    public static Item Create(LocalizedText? ingredients = null) => Item.Create(
        Text("Frieten"),
        Text("Vers"),
        ingredients ?? Text("Aardappelen"),
        Price.Create(3m),
        StockQuantity.Create(10),
        MinimumStockQuantity.Create(2),
        [Allergen.Gluten()],
        true);
}
