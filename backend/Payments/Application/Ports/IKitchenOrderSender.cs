using FrituurApp.Payments.Domain.Events;

namespace FrituurApp.Payments.Application.Ports;

public interface IKitchenOrderSender
{
    Task SendOrderToKitchenAsync(
        PaymentSucceededEvent payment,
        CancellationToken cancellationToken = default);
}
