using System.Text.Json;
using FrituurApp.Backend.Tests.TestDoubles;
using FrituurApp.Inventory.Domain.Items;
using FrituurApp.Shared.Domain;
using FrituurApp.Tickets.Application.Tickets;
using FrituurApp.Tickets.Domain.Tickets;
using FrituurApp.Tickets.Domain.Tickets.ValueObjects;
using InventoryText = FrituurApp.Inventory.Domain.Items.ValueObjects.LocalizedText;

namespace FrituurApp.Backend.Tests;

public sealed class DomainRegressionTests
{
    [Fact]
    public void UpdatingIngredientsChangesThePropertyAndOmittingThemPreservesIt()
    {
        InventoryText updated = TestItems.Text("Aardappelen en zout");
        Item item = TestItems.Create(TestItems.Text("Aardappelen"));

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
        TicketItem item = TicketItem.Create(1, Guid.NewGuid(), "Burger", "Burger", 1, extras: extras, without: without);

        extras[0] = "Spek";
        without[0] = "Ui";

        Assert.Equal("Kaas", Assert.Single(item.Extras));
        Assert.Equal("Sla", Assert.Single(item.Without));
        Assert.Throws<NotSupportedException>(() => ((IList<string>)item.Extras)[0] = "Spek");
    }

    [Fact]
    public void TypedAggregateIdentityStillSerializesAsAGuidInTheApiResponse()
    {
        Ticket ticket = TestTickets.Create(DateTime.UtcNow);
        Assert.IsAssignableFrom<IEntityId>(ticket.Id);
        Assert.NotEqual(Guid.Empty, ticket.Id.Value);

        JsonElement response = JsonSerializer.SerializeToElement(ticket.ToData());
        Assert.Equal(ticket.Id.Value, response.GetProperty("Id").GetGuid());
    }
}
