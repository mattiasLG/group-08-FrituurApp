using FrituurApp.Payments.Domain.Entities;

namespace FrituurApp.Payments.Application.Ports;

public interface IPaymentProcessor
{
    Task<bool> TryProcessPaymentAsync(
        Payment payment,
        CancellationToken cancellationToken = default);
}
