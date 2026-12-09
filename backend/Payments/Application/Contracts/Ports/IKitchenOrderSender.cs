using FrituurApp.Payments.Domain.Payments.Events;

namespace FrituurApp.Payments.Application.Contracts.Ports;

public interface IKitchenOrderSender
{
    Task SendOrderToKitchen(PaymentSucceeded payment, CancellationToken cancellationToken = default);
}
