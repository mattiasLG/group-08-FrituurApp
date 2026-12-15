using FrituurApp.Shared.Domain.DomainEvents;

namespace FrituurApp.Tickets.Domain.Tickets.Events;

public sealed class TicketStatusChanged(TicketId ticketId, Guid orderId, TicketStatus status, int version)
    : BaseDomainEvent(nameof(TicketStatusChanged), nameof(Ticket), "Tickets")
{
    public Guid EventId { get; } = Guid.NewGuid();
    public TicketId TicketId { get; } = ticketId;
    public Guid OrderId { get; } = orderId;
    public TicketStatus Status { get; } = status;
    public int Version { get; } = version;
}
