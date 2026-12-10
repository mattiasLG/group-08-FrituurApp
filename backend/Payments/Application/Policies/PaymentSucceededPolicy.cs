using FrituurApp.Payments.Application.Ports;
using FrituurApp.Payments.Domain.Events;

namespace FrituurApp.Payments.Application.Policies;

public sealed class PaymentSucceededPolicy(
    IPaymentConfirmationEmailSender emailSender,
    IKitchenOrderSender kitchenOrderSender)
{
    public async Task HandleAsync(
        PaymentSucceededEvent payment,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(payment);

        await Task.WhenAll(
            emailSender.SendPaymentConfirmationAsync(payment, cancellationToken),
            kitchenOrderSender.SendOrderToKitchenAsync(payment, cancellationToken));
    }
}
