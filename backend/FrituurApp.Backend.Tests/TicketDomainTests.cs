using FrituurApp.Backend.Tests.TestDoubles;
using FrituurApp.Tickets.Domain.Tickets;

namespace FrituurApp.Backend.Tests;

public sealed class TicketDomainTests
{
    private static readonly DateTime Now = DateTime.UtcNow;

    [Fact]
    public void TicketNeedsAValidOrderAndItems()
    {
        TicketItem item = TicketItem.Create(1, Guid.NewGuid(), "Frieten", "Fries", 1);

        Assert.Throws<TicketDomainException>(() => Ticket.Create(Guid.Empty, Guid.NewGuid(), 1, [item], Now));
        Assert.Throws<TicketDomainException>(() => Ticket.Create(Guid.NewGuid(), Guid.Empty, 1, [item], Now));
        Assert.Throws<TicketDomainException>(() => Ticket.Create(Guid.NewGuid(), Guid.NewGuid(), 0, [item], Now));
        Assert.Throws<TicketDomainException>(() => Ticket.Create(Guid.NewGuid(), Guid.NewGuid(), 1, [], Now));
        Assert.Throws<TicketDomainException>(() => Ticket.Create(Guid.NewGuid(), Guid.NewGuid(), 1, [item, item], Now));
    }

    [Fact]
    public void TicketTimesMustBeUtc()
    {
        TicketItem item = TicketItem.Create(1, Guid.NewGuid(), "Frieten", "Fries", 1);

        Assert.Throws<TicketDomainException>(() =>
            Ticket.Create(Guid.NewGuid(), Guid.NewGuid(), 1, [item], DateTime.Now));
    }

    [Fact]
    public void ItemsAreSortedByLineNumber()
    {
        Ticket ticket = Ticket.Create(Guid.NewGuid(), Guid.NewGuid(), 7,
        [
            TicketItem.Create(2, Guid.NewGuid(), "Burger", null, 1),
            TicketItem.Create(1, Guid.NewGuid(), "Frieten", null, 1)
        ], Now);

        Assert.Equal([1, 2], ticket.Items.Select(item => item.LineNumber));
    }

    [Fact]
    public void WaitingTicketCannotBeClosedAndDoneTicketCannotBeOpened()
    {
        Ticket waiting = TestTickets.Create(Now);
        Assert.Throws<TicketDomainException>(() => waiting.Close(Now));

        Ticket done = TestTickets.Create(Now);
        done.Open(Now);
        done.Close(Now);
        Assert.Throws<TicketDomainException>(() => done.Open(Now));
    }

    [Fact]
    public void TicketItemIsValidatedAndCleanedUp()
    {
        Assert.Throws<TicketDomainException>(() => TicketItem.Create(0, Guid.NewGuid(), "Frieten", null, 1));
        Assert.Throws<TicketDomainException>(() => TicketItem.Create(1, Guid.Empty, "Frieten", null, 1));
        Assert.Throws<TicketDomainException>(() => TicketItem.Create(1, Guid.NewGuid(), " ", null, 1));
        Assert.Throws<TicketDomainException>(() => TicketItem.Create(1, Guid.NewGuid(), "Frieten", null, 0));

        TicketItem item = TicketItem.Create(1, Guid.NewGuid(), " Frieten ", " ", 1, " ", [" Mayo ", ""], null, " ");

        Assert.Equal("Frieten", item.NameNl);
        Assert.Equal("Frieten", item.NameEn);
        Assert.Null(item.Portion);
        Assert.Equal(["Mayo"], item.Extras);
        Assert.Empty(item.Without);
        Assert.Null(item.Note);
    }
}
