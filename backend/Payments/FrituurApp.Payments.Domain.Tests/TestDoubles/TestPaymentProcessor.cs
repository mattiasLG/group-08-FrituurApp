using FrituurApp.Payments.Application.Contracts.Ports;
using FrituurApp.Payments.Domain.Payments;

namespace FrituurApp.Payments.Domain.Tests.TestDoubles;

internal sealed class TestPaymentProcessor(bool successful) : IPaymentProcessor
{
    public Payment? ProcessedPayment { get; private set; }

    public Task<bool> TryProcessPayment(Payment payment, CancellationToken cancellationToken = default)
    {
        ProcessedPayment = payment;
        return Task.FromResult(successful);
    }
}
