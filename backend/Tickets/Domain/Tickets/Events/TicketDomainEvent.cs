using FrituurApp.Shared.Domain.DomainEvents;

namespace FrituurApp.Tickets.Domain.Tickets.Events;

public abstract class TicketDomainEvent(string eventName) : BaseDomainEvent(
    eventName: eventName,
    aggregateName: nameof(Ticket),
    boundedContext: "Tickets"
);
