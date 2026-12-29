using FrituurApp.Communication.Wolverine.Events.Orders;
using FrituurApp.Payments.Application.Payments;
using FrituurApp.Shared.Application.Contracts.Ports;
using Microsoft.Extensions.Logging;

namespace FrituurApp.Payments.Infrastructure.Messaging.IntegrationEvents.IntegrationHandlers;

public sealed class WhenOrderPendingPaymentMakePayment(
    IUseCase<CreatePaymentInput, Guid> CreatePayment,
    ILogger<WhenOrderPendingPaymentMakePayment> logger
)
{
    public async Task HandleAsync(OrderPendingPayment message)
    {
        logger.LogInformation(
            "Handling {EventName} for Order {OrderId}",
            nameof(OrderPendingPayment),
            message.OrderId
        );

        await CreatePayment.Execute(
            new CreatePaymentInput(
                message.OrderId,
                message.TotalAmount
            )
        );
    }
}