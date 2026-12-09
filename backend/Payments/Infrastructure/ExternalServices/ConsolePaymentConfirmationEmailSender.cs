using FrituurApp.Payments.Application.Contracts.Ports;
using FrituurApp.Payments.Domain.Payments.Events;
using Microsoft.Extensions.Logging;

namespace FrituurApp.Payments.Infrastructure.ExternalServices;

/// <summary>Logs the confirmation instead of sending a real email.</summary>
public sealed class ConsolePaymentConfirmationEmailSender(
    ILogger<ConsolePaymentConfirmationEmailSender> logger
) : IPaymentConfirmationEmailSender
{
    public Task SendPaymentConfirmation(PaymentSucceeded payment, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(payment);
        cancellationToken.ThrowIfCancellationRequested();

        logger.LogInformation(
            "Payment confirmation email for payment {PaymentId}, order {OrderId}.",
            payment.PaymentId.Value,
            payment.OrderId);

        return Task.CompletedTask;
    }
}
