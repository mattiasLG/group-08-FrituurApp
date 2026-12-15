using FrituurApp.Tickets.Application.UseCases.CreateTicketFromPayment;
using FrituurApp.Tickets.Shared.IntegrationEvents;
using Microsoft.Extensions.Logging;
using Wolverine;

namespace FrituurApp.Tickets.Infrastructure.Messaging;

/// <summary>Wolverine handler: a paid order arrives in the kitchen and becomes a ticket.</summary>
public sealed class WhenOrderPaidCreateTicket(
    CreateTicketFromPaymentUseCase createTicket,
    ILogger<WhenOrderPaidCreateTicket> logger
) : IWolverineHandler
{
    public async Task Handle(OrderPaidIntegrationEvent message, CancellationToken cancellationToken)
    {
        logger.LogInformation(
            "Creating a kitchen ticket for order {OrderId} (event {EventId}).",
            message.OrderId,
            message.EventId);

        await createTicket.HandleAsync(OrderPaidMapping.ToCommand(message), cancellationToken);
    }
}
