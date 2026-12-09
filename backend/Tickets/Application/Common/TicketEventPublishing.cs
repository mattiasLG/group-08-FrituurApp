using FrituurApp.Shared.Application.Contracts.Ports;
using FrituurApp.Tickets.Application.Ports;
using FrituurApp.Tickets.Domain.Events;
using FrituurApp.Tickets.Shared.IntegrationEvents;
namespace FrituurApp.Tickets.Application.Common;

public sealed class PublishTicketStatusChanges(ITicketStatusPublisher publisher) : IPolicy<TicketStatusChangedEvent>
{
    public Task Execute(TicketStatusChangedEvent domainEvent) =>
        publisher.PublishAsync(new TicketStatusChangedIntegrationEvent(
            domainEvent.EventId, domainEvent.TicketId, domainEvent.OrderId,
            domainEvent.Status.ToString(), domainEvent.Version, domainEvent.OccurredOnUtc));
}
