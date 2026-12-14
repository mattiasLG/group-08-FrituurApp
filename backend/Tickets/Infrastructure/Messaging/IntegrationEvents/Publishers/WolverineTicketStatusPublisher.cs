using FrituurApp.Tickets.Application.Contracts.Ports;
using FrituurApp.Tickets.Shared.IntegrationEvents;
using Wolverine;

namespace FrituurApp.Tickets.Infrastructure.Messaging.IntegrationEvents.Publishers;

/// <summary>Publishes the ticket status on the Wolverine bus; every subscribed context receives it.</summary>
public sealed class WolverineTicketStatusPublisher(IMessageBus bus) : ITicketStatusPublisher
{
    public async Task Publish(
        TicketStatusChangedIntegrationEvent integrationEvent,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(integrationEvent);

        await bus.PublishAsync(integrationEvent);
    }
}
