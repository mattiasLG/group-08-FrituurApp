using FrituurApp.Communication.Wolverine.Events.Payments;
using FrituurApp.Orders.Application.Orders;
using FrituurApp.Shared.Application.Contracts.Ports;
using Microsoft.Extensions.Logging;

namespace FrituurApp.Orders.Infrastructure.Messaging.IntegrationEvents.IntegrationHandlers;

public sealed class WhenPaymentCreatedSetOrderToPayingConsumer(
    IUseCase<SetOrderToPayingStatusInput> handleReservationResult,
    ILogger<WhenPaymentCreatedSetOrderToPayingConsumer> logger
)
{
    public async Task HandleAsync(PaymentCreated message)
    {
        logger.LogInformation(
            "Handling {EventName} for Order {OrderId}",
            nameof(PaymentCreated),
            message.OrderId
        );

        await handleReservationResult.Execute(
            new SetOrderToPayingStatusInput(
                message.OrderId
            )
        );
    }
}