using FrituurApp.Inventory.Domain.Items;
using FrituurApp.Inventory.Domain.Items.ValueObjects;
using FrituurApp.Tickets.Domain.ValueObjects;
using FrituurApp.Shared.Domain;
using FrituurApp.Tickets.Application.Common;
using System.Text.Json;
using InventoryAllergen = FrituurApp.Inventory.Domain.Enums.Allergen;

namespace FrituurApp.Backend.Tests;

public sealed class DomainRegressionTests
{
    [Fact]
    public void UpdatingIngredientsChangesThePropertyAndOmittingThemPreservesIt()
    {
        var original = Text("Aardappelen");
        var updated = Text("Aardappelen en zout");
        var item = Item.Create(Text("Frieten"), Text("Vers"), original, Price.Create(3m),
            StockQuantity.Create(10), MinimumStockQuantity.Create(2), [InventoryAllergen.Gluten()], true);
        item.Update(ingredients: updated);
        Assert.Same(updated, item.Ingredients);
        item.Update(isAvailable: false);
        Assert.Same(updated, item.Ingredients);
    }

    [Fact]
    public void TicketOptionsCannotBeChangedThroughTheSourceOrReturnedCollection()
    {
        string[] extras = ["Kaas"];
        string[] without = ["Sla"];
        var item = TicketItem.Create(1, Guid.NewGuid(), "Burger", "Burger", 1, extras: extras, without: without);
        extras[0] = "Spek";
        without[0] = "Ui";
        Assert.Equal("Kaas", Assert.Single(item.Extras));
        Assert.Equal("Sla", Assert.Single(item.Without));
        Assert.Throws<NotSupportedException>(() => ((IList<string>)item.Extras)[0] = "Spek");
    }

    [Fact]
    public void TypedAggregateIdentityStillSerializesAsAGuidInTheApiResponse()
    {
        var ticket = DomainEventTests.CreateTicket(DateTime.UtcNow);
        Assert.IsAssignableFrom<IEntityId>(ticket.Id);
        Assert.NotEqual(Guid.Empty, ticket.Id.Value);
        JsonElement response = JsonSerializer.SerializeToElement(ticket.ToDto());
        Assert.Equal(ticket.Id.Value, response.GetProperty("Id").GetGuid());
    }

    private static LocalizedText Text(string text) => LocalizedText.Create(
        new Dictionary<Language, string> { [Language.Nl] = text, [Language.En] = text });
}
