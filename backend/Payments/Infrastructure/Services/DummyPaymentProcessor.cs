using FrituurApp.Payments.Application.Ports;
using FrituurApp.Payments.Domain.Entities;
using Microsoft.Extensions.Options;

namespace FrituurApp.Payments.Infrastructure.Services;

public sealed class DummyPaymentProcessor(IOptions<PaymentProcessorOptions> options)
    : IPaymentProcessor
{
    public Task<bool> TryProcessPaymentAsync(
        Payment payment,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(payment);
        cancellationToken.ThrowIfCancellationRequested();

        var successful =
            Random.Shared.Next(0, 100) < options.Value.SuccessRatePercent;
        return Task.FromResult(successful);
    }
}
