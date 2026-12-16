using FrituurApp.Tickets.Domain.Tickets;

namespace FrituurApp.Tickets.Domain.Tests;

public sealed class TicketItemTests
{
    private static readonly Guid Product = Guid.NewGuid();
    [Fact] public void Create_SetsProvidedValues()
    {
        var item = TicketItem.Create(2, Product, " Frieten ", " Fries ", 3, " Large ", [" Mayo "], [" Onion "], " No salt ");
        Assert.Equal(2, item.LineNumber); Assert.Equal(Product, item.ProductId); Assert.Equal("Frieten", item.NameNl); Assert.Equal("Fries", item.NameEn);
        Assert.Equal(3, item.Quantity); Assert.Equal("Large", item.Portion); Assert.Equal(new[] {"Mayo"}, item.Extras); Assert.Equal(new[] {"Onion"}, item.Without); Assert.Equal("No salt", item.Note);
    }
    [Theory][InlineData(0)][InlineData(-1)] public void Create_RejectsInvalidLine(int line) => Assert.Throws<TicketDomainException>(() => TicketItem.Create(line, Product, "Naam", "Name", 1));
    [Fact] public void Create_RejectsEmptyProductId() => Assert.Throws<TicketDomainException>(() => TicketItem.Create(1, Guid.Empty, "Naam", "Name", 1));
    [Theory][InlineData(null)][InlineData("")][InlineData("   ")] public void Create_RejectsMissingDutchName(string? name) => Assert.Throws<TicketDomainException>(() => TicketItem.Create(1, Product, name!, "Name", 1));
    [Theory][InlineData(0)][InlineData(-2)] public void Create_RejectsNonPositiveQuantity(int quantity) => Assert.Throws<TicketDomainException>(() => TicketItem.Create(1, Product, "Naam", "Name", quantity));
    [Theory][InlineData(null)][InlineData("")][InlineData("   ")] public void Create_FallsBackEnglishNameToDutch(string? name) { var item = TicketItem.Create(1, Product, " Frieten ", name, 1); Assert.Equal("Frieten", item.NameEn); }
    [Fact] public void Create_TrimsEnglishName() { Assert.Equal("Fries", TicketItem.Create(1, Product, "Frieten", " Fries ", 1).NameEn); }
    [Fact] public void Create_CleansOptionalText() { var item = TicketItem.Create(1, Product, "Naam", null, 1, "  ", null, null, " "); Assert.Null(item.Portion); Assert.Null(item.Note); }
    [Fact] public void Create_CleansExtrasAndWithout() { var item = TicketItem.Create(1, Product, "Naam", null, 1, extras: [" mayo ", " ", "ketchup"], without: ["sla", " "]); Assert.Equal(new[] {"mayo", "ketchup"}, item.Extras); Assert.Equal(new[] {"sla"}, item.Without); }
    [Fact] public void Create_NullListsBecomeEmpty() { var item = TicketItem.Create(1, Product, "Naam", null, 1, extras: null, without: null); Assert.Empty(item.Extras); Assert.Empty(item.Without); }
}
