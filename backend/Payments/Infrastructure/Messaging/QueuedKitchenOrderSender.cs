using FrituurApp.Payments.Application.Ports;
using FrituurApp.Payments.Domain.Events;

namespace FrituurApp.Payments.Infrastructure.Messaging;

public sealed class QueuedKitchenOrderSender(PaymentSucceededMessageQueue queue)
    : IKitchenOrderSender
{
    public async Task SendOrderToKitchenAsync(
        PaymentSucceededEvent payment,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(payment);
        await queue.PublishAsync(payment, cancellationToken);
    }
}
