using FrituurApp.Payments.Domain.Payments.Events;

namespace FrituurApp.Payments.Application.Contracts.Ports;

public interface IPaymentConfirmationEmailSender
{
    Task SendPaymentConfirmation(PaymentSucceeded payment, CancellationToken cancellationToken = default);
}
