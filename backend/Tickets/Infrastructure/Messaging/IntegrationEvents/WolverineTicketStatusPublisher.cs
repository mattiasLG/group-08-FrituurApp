using FrituurApp.Tickets.Application.Contracts.Ports;
using FrituurApp.Tickets.Shared.IntegrationEvents;
using Wolverine;

namespace FrituurApp.Tickets.Infrastructure.Messaging.IntegrationEvents;

/// <summary>Publishes the ticket status on the Wolverine message bus, so other contexts (e.g. Orders) can follow it.</summary>
public sealed class WolverineTicketStatusPublisher(IMessageBus bus) : ITicketStatusPublisher
{
    public async Task Publish(TicketStatusChangedIntegrationEvent integrationEvent)
    {
        ArgumentNullException.ThrowIfNull(integrationEvent);

        await bus.PublishAsync(integrationEvent);
    }
}
