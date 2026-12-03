using FrituurApp.Tickets.Application.Ports;
using FrituurApp.Tickets.Domain.Entities;
using FrituurApp.Tickets.Domain.Events;
using FrituurApp.Tickets.Shared.IntegrationEvents;

namespace FrituurApp.Tickets.Application.Common;

internal static class TicketEventPublishing
{
    public static async Task PublishStatusChangesAsync(this ITicketStatusPublisher publisher, Ticket ticket, CancellationToken cancellationToken)
    {
        foreach (var domainEvent in ticket.DomainEvents.OfType<TicketStatusChangedEvent>())
        {
            var integrationEvent = new TicketStatusChangedIntegrationEvent(
                Guid.NewGuid(),
                domainEvent.TicketId,
                domainEvent.OrderId,
                domainEvent.Status.ToString(),
                domainEvent.version,
                domainEvent.OccurredOnUtc);

            await publisher.PublishAsync(integrationEvent, cancellationToken);
        }

        ticket.ClearDomainEvents();
    }
}