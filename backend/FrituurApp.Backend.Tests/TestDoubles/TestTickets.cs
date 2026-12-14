using FrituurApp.Tickets.Domain.Tickets;

namespace FrituurApp.Backend.Tests.TestDoubles;

internal static class TestTickets
{
    public static Ticket Create(DateTime now) => Ticket.Create(
        Guid.NewGuid(), Guid.NewGuid(), 123,
        [TicketItem.Create(1, Guid.NewGuid(), "Frieten", "Fries", 2)], now);
}
