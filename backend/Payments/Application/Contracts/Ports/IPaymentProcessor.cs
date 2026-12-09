using FrituurApp.Payments.Domain.Payments;

namespace FrituurApp.Payments.Application.Contracts.Ports;

public interface IPaymentProcessor
{
    Task<bool> TryProcessPayment(Payment payment, CancellationToken cancellationToken = default);
}
