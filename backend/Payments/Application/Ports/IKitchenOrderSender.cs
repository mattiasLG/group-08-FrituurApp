using FrituurApp.Payments.Domain.Events;

namespace FrituurApp.Payments.Application.Ports;

public interface IKitchenOrderSender
{
    Task SendOrderToKitchenAsync(
        PaymentResultEvent payment,
        CancellationToken cancellationToken = default);
}
