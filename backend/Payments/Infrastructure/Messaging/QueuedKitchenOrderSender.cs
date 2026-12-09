using FrituurApp.Payments.Application.Contracts.Ports;
using FrituurApp.Payments.Domain.Payments.Events;

namespace FrituurApp.Payments.Infrastructure.Messaging;

public sealed class QueuedKitchenOrderSender(PaymentSucceededMessageQueue queue) : IKitchenOrderSender
{
    public async Task SendOrderToKitchen(PaymentSucceeded payment, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(payment);
        await queue.Publish(payment, cancellationToken);
    }
}
