using FrituurApp.Shared.Application.Contracts.Ports;
using FrituurApp.Shared.Logging;
using FrituurApp.Tickets.Application.Contracts.Ports;
using FrituurApp.Tickets.Domain.Tickets.Events;
using FrituurApp.Tickets.Shared.IntegrationEvents;
using Microsoft.Extensions.Logging;

namespace FrituurApp.Tickets.Application.Tickets;

/// <summary>Tells the other bounded contexts that a ticket moved to a new status.</summary>
public sealed class WhenTicketStatusChangedPublishIntegrationEvent(
    ITicketStatusPublisher publisher,
    ILogger<WhenTicketStatusChangedPublishIntegrationEvent> logger
) : IPolicy<TicketStatusChanged>
{
    public async Task Execute(TicketStatusChanged domainEvent)
    {
        await publisher.Publish(new TicketStatusChangedIntegrationEvent(
            domainEvent.EventId,
            domainEvent.TicketId.Value,
            domainEvent.OrderId,
            domainEvent.Status.ToString(),
            domainEvent.Version,
            domainEvent.OccurredOn));

        logger.LogTicketStatusChanged(
            domainEvent.TicketId.Value,
            domainEvent.OrderId,
            domainEvent.Status.ToString(),
            domainEvent.Version);
    }
}
