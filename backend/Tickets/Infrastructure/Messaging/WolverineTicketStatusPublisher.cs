using FrituurApp.Tickets.Application.Ports;
using FrituurApp.Tickets.Shared.IntegrationEvents;
using Wolverine;

namespace FrituurApp.Tickets.Infrastructure.Messaging;

/// <summary>Publishes the ticket status on the Wolverine message bus, so other contexts (e.g. Orders) can follow it.</summary>
public sealed class WolverineTicketStatusPublisher(IMessageBus bus) : ITicketStatusPublisher
{
    public async Task PublishAsync(
        TicketStatusChangedIntegrationEvent integrationEvent,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(integrationEvent);

        await bus.PublishAsync(integrationEvent);
    }
}
