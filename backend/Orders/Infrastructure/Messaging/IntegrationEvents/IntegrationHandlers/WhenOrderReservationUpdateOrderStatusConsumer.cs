using FrituurApp.Communication.Wolverine.Events.Inventory;
using FrituurApp.Orders.Application.Orders;
using FrituurApp.Shared.Application.Contracts.Ports;
using Microsoft.Extensions.Logging;

namespace FrituurApp.Orders.Infrastructure.Messaging.IntegrationEvents.IntegrationHandlers;

public sealed class WhenOrderReservationUpdateOrderStatusConsumer(
    IUseCase<HandleOrderReservationResultInput> handleReservationResult,
    ILogger<WhenOrderReservationUpdateOrderStatusConsumer> logger
)
{
    public async Task HandleAsync(OrderReservationResult message)
    {
        logger.LogInformation(
            "Handling {EventName} for Order {OrderId}",
            nameof(OrderReservationResult),
            message.OrderId
        );

        await handleReservationResult.Execute(
            new HandleOrderReservationResultInput(
                message.OrderId,
                message.IsSucceeded
            )
        );
    }
}