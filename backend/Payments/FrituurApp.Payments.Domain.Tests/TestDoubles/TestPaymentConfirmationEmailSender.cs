using FrituurApp.Payments.Application.Contracts.Ports;
using FrituurApp.Payments.Domain.Payments.Events;

namespace FrituurApp.Payments.Domain.Tests.TestDoubles;

internal sealed class TestPaymentConfirmationEmailSender : IPaymentConfirmationEmailSender
{
    public PaymentSucceeded? SentPayment { get; private set; }

    public Task SendPaymentConfirmation(PaymentSucceeded payment, CancellationToken cancellationToken = default)
    {
        SentPayment = payment;
        return Task.CompletedTask;
    }
}
