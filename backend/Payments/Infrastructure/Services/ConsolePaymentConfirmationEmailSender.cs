using FrituurApp.Payments.Application.Ports;
using FrituurApp.Payments.Domain.Events;
using Microsoft.Extensions.Logging;

namespace FrituurApp.Payments.Infrastructure.Services;

public sealed class ConsolePaymentConfirmationEmailSender(
    ILogger<ConsolePaymentConfirmationEmailSender> logger)
    : IPaymentConfirmationEmailSender
{
    public Task SendPaymentConfirmationAsync(
        PaymentSucceededEvent payment,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(payment);
        cancellationToken.ThrowIfCancellationRequested();

        logger.LogInformation(
            "Payment confirmation email for payment {PaymentId}, order {OrderId}.",
            payment.PaymentId,
            payment.OrderId);

        return Task.CompletedTask;
    }
}
