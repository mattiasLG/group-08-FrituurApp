using Aornis;
using FrituurApp.Payments.Application.Contracts.Data;

namespace FrituurApp.Payments.Application.Contracts.Ports;

public interface IPaymentByIdQuery
{
    Task<Optional<PaymentData>> Fetch(Guid paymentId, CancellationToken cancellationToken = default);
}
