using FrituurApp.Payments.Application.Contracts.Data;
using FrituurApp.Payments.Application.Contracts.Ports;

namespace FrituurApp.Payments.Application.UseCases.GetPayment;

public sealed class GetPaymentUseCase(IGetPayment getPayment)
{
    public Task<PaymentData?> HandleAsync(
        GetPaymentQuery query,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(query);
        return getPayment.Fetch(query.PaymentId, cancellationToken);
    }
}
