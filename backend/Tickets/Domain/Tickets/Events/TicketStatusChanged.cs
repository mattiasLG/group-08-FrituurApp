namespace FrituurApp.Tickets.Domain.Tickets.Events;

public sealed class TicketStatusChanged(
    TicketId ticketId,
    Guid orderId,
    TicketStatus status,
    int version
) : TicketDomainEvent(nameof(TicketStatusChanged))
{
    public TicketId TicketId { get; private init; } = ticketId;
    public Guid OrderId { get; private init; } = orderId;
    public TicketStatus Status { get; private init; } = status;
    public int Version { get; private init; } = version;
}
