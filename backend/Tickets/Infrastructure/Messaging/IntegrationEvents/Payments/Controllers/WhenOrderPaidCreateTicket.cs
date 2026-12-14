using FrituurApp.Shared.Application.Contracts.Ports;
using FrituurApp.Shared.Logging;
using FrituurApp.Tickets.Application.Contracts.Data;
using FrituurApp.Tickets.Application.Tickets;
using FrituurApp.Tickets.Infrastructure.Messaging.IntegrationEvents.Payments.ACLs;
using FrituurApp.Tickets.Shared.IntegrationEvents;
using Microsoft.Extensions.Logging;
using Wolverine;

namespace FrituurApp.Tickets.Infrastructure.Messaging.IntegrationEvents.Payments.Controllers;

/// <summary>Wolverine handler: a paid order arrives in the kitchen and becomes a ticket.</summary>
public sealed class WhenOrderPaidCreateTicket(
    IUseCase<CreateTicketFromPaymentInput, TicketData> createTicket,
    ILogger<WhenOrderPaidCreateTicket> logger
) : IWolverineHandler
{
    public async Task Handle(OrderPaidIntegrationEvent message, CancellationToken cancellationToken)
    {
        logger.LogHandlingIntegrationEvent(nameof(WhenOrderPaidCreateTicket), message.EventId);

        await createTicket.Execute(OrderPaidAcl.ToInput(message), cancellationToken);
    }
}
