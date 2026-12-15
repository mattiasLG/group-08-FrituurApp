using FrituurApp.Shared.Domain.DomainEvents;

namespace FrituurApp.Tickets.Domain.Tickets.Events;

public sealed class TicketCreated(TicketId ticketId, Guid orderId)
    : BaseDomainEvent(nameof(TicketCreated), nameof(Ticket), "Tickets")
{
    public TicketId TicketId { get; } = ticketId;
    public Guid OrderId { get; } = orderId;
}
