using FrituurApp.Payments.Domain.Events;

namespace FrituurApp.Payments.Application.Ports;

public interface IPaymentConfirmationEmailSender
{
    Task SendPaymentConfirmationAsync(
        PaymentSucceededEvent payment,
        CancellationToken cancellationToken = default);
}
