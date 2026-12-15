using FrituurApp.Shared.Application.Contracts.Ports;
using FrituurApp.Tickets.Application.Contracts.Ports;
using FrituurApp.Tickets.Domain.Tickets.Events;
using FrituurApp.Tickets.Shared.IntegrationEvents;

namespace FrituurApp.Tickets.Application.Tickets;

/// <summary>Policy: once a status change is saved, tell the other contexts about it.</summary>
public sealed class WhenTicketStatusChangedPublishIntegrationEvent(
    ITicketStatusPublisher publisher
) : IPolicy<TicketStatusChanged>
{
    public Task Execute(TicketStatusChanged domainEvent)
    {
        return publisher.Publish(new TicketStatusChangedIntegrationEvent(
            domainEvent.EventId,
            domainEvent.TicketId.Value,
            domainEvent.OrderId,
            domainEvent.Status.ToString(),
            domainEvent.Version,
            domainEvent.OccurredOn
        ));
    }
}
