using FrituurApp.Payments.Application.Contracts.Ports;
using FrituurApp.Payments.Domain.Payments;
using Microsoft.Extensions.Options;

namespace FrituurApp.Payments.Infrastructure.ExternalServices;

/// <summary>Stand-in for a real payment gateway: succeeds for a configurable share of payments.</summary>
public sealed class DummyPaymentProcessor(IOptions<PaymentProcessorOptions> options) : IPaymentProcessor
{
    public Task<bool> TryProcessPayment(Payment payment, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(payment);
        cancellationToken.ThrowIfCancellationRequested();

        bool successful = Random.Shared.Next(0, 100) < options.Value.SuccessRatePercent;
        return Task.FromResult(successful);
    }
}
