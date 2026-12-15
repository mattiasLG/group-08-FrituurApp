using FrituurApp.Shared.Application.Contracts.Ports;
using FrituurApp.Tickets.Application.Contracts.Data;
using FrituurApp.Tickets.Application.Tickets;
using FrituurApp.Tickets.Shared.IntegrationEvents;
using Microsoft.Extensions.Logging;
using Wolverine;

namespace FrituurApp.Tickets.Infrastructure.Messaging.IntegrationEvents;

/// <summary>Wolverine handler: a paid order arrives in the kitchen and becomes a ticket.</summary>
public sealed class WhenOrderPaidCreateTicket(
    IUseCase<CreateTicketFromPaymentInput, TicketData> createTicket,
    ILogger<WhenOrderPaidCreateTicket> logger
) : IWolverineHandler
{
    public async Task Handle(OrderPaidIntegrationEvent message)
    {
        logger.LogInformation(
            "Creating a kitchen ticket for order {OrderId} (event {EventId}).",
            message.OrderId,
            message.EventId);

        await createTicket.Execute(OrderPaidMapping.ToInput(message));
    }
}
