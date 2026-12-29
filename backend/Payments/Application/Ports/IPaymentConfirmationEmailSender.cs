using FrituurApp.Payments.Domain.Events;

namespace FrituurApp.Payments.Application.Ports;

public interface IPaymentConfirmationEmailSender
{
    Task SendPaymentConfirmationAsync(
        PaymentResultEvent payment,
        CancellationToken cancellationToken = default);
}
