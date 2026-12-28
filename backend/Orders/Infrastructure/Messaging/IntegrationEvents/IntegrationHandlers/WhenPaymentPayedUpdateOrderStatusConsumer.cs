using FrituurApp.Communication.Wolverine.Events.Payments;
using FrituurApp.Orders.Application.Orders;
using FrituurApp.Shared.Application.Contracts.Ports;
using Microsoft.Extensions.Logging;

namespace FrituurApp.Orders.Infrastructure.Messaging.IntegrationEvents.IntegrationHandlers;

public sealed class WhenPaymentPayedUpdateOrderStatusConsumer(
    IUseCase<HandlePaymentPayedResultInput> handleReservationResult,
    ILogger<WhenPaymentPayedUpdateOrderStatusConsumer> logger
)
{
    public async Task HandleAsync(PaymentPayedResult message)
    {
        logger.LogInformation(
            "Handling {EventName} for Order {OrderId}",
            nameof(PaymentPayedResult),
            message.OrderId
        );

        await handleReservationResult.Execute(
            new HandlePaymentPayedResultInput(
                message.OrderId,
                message.IsSucceeded
            )
        );
    }
}