using FrituurApp.Payments.Application.Contracts.Data;

namespace FrituurApp.Payments.Application.Contracts.Ports;

public interface IGetPayment
{
    Task<PaymentData?> Fetch(Guid paymentId, CancellationToken cancellationToken = default);
}
