using FrituurApp.Tickets.Shared.IntegrationEvents;

namespace FrituurApp.Tickets.Application.Ports;

public interface ITicketStatusPublisher
{
    Task PublishAsync(
        TicketStatusChangedIntegrationEvent integrationEvent,
        CancellationToken cancellationToken = default
    );
}
