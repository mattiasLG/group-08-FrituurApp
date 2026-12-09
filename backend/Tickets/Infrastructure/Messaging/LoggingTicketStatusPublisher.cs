using FrituurApp.Tickets.Application.Ports;
using FrituurApp.Tickets.Shared.IntegrationEvents;
using Microsoft.Extensions.Logging;

namespace FrituurApp.Tickets.Infrastructure.Messaging;

public sealed class LoggingTicketStatusPublisher(ILogger<LoggingTicketStatusPublisher> logger) : ITicketStatusPublisher
{
    public Task PublishAsync(TicketStatusChangedIntegrationEvent integrationEvent, CancellationToken cancellationToken = default)
    {
        logger.LogInformation(
            "Ticket {TicketId} for order {OrderId} is now {Status} (version {Version}).",
            integrationEvent.TicketId,
            integrationEvent.OrderId,
            integrationEvent.Status,
            integrationEvent.Version
        );

        return Task.CompletedTask;
    }
}