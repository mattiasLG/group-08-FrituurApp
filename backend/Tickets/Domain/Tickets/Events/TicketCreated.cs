namespace FrituurApp.Tickets.Domain.Tickets.Events;

public sealed class TicketCreated(TicketId ticketId, Guid orderId) : TicketDomainEvent(nameof(TicketCreated))
{
    public TicketId TicketId { get; private init; } = ticketId;
    public Guid OrderId { get; private init; } = orderId;
}
