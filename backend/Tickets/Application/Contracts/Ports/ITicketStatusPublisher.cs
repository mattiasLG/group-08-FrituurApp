using FrituurApp.Tickets.Shared.IntegrationEvents;

namespace FrituurApp.Tickets.Application.Contracts.Ports;

public interface ITicketStatusPublisher
{
    Task Publish(
        TicketStatusChangedIntegrationEvent integrationEvent,
        CancellationToken cancellationToken = default
    );
}
