using FrituurApp.Tickets.Domain.Tickets;
using FrituurApp.Tickets.Domain.Tickets.Events;

namespace FrituurApp.Tickets.Domain.Tests;

public sealed class TicketIdAndEventTests
{
    [Fact] public void TicketId_StoresGuid() { var value = Guid.NewGuid(); Assert.Equal(value, new TicketId(value).Value); }
    [Fact] public void TicketId_DefaultValueIsEmpty() => Assert.Equal(Guid.Empty, default(TicketId).Value);
    [Fact] public void TicketCreated_ContainsTicketAndOrderIds() { var ticket = Ticket.Create(Guid.NewGuid(), Guid.NewGuid(), 1, [TicketItem.Create(1, Guid.NewGuid(), "Naam", null, 1)], DateTime.UtcNow); var e = Assert.Single(ticket.DomainEvents.OfType<TicketCreated>()); Assert.Equal(ticket.Id, e.TicketId); Assert.Equal(ticket.OrderId, e.OrderId); }
    [Fact] public void TicketStatusChanged_ContainsStateAndUniqueEventId() { var id = new TicketId(Guid.NewGuid()); var order = Guid.NewGuid(); var e = new TicketStatusChanged(id, order, TicketStatus.Preparing, 1); Assert.NotEqual(Guid.Empty, e.EventId); Assert.Equal(id, e.TicketId); Assert.Equal(order, e.OrderId); Assert.Equal(TicketStatus.Preparing, e.Status); Assert.Equal(1, e.Version); }
}
