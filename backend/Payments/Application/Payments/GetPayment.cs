using Aornis;
using FrituurApp.Payments.Application.Contracts.Data;
using FrituurApp.Payments.Application.Contracts.Ports;
using FrituurApp.Shared.Application.Contracts.Ports;

namespace FrituurApp.Payments.Application.Payments;

public sealed class GetPayment(
    IPaymentByIdQuery paymentByIdQuery
) : IUseCase<GetPaymentInput, Optional<PaymentData>>
{
    public Task<Optional<PaymentData>> Execute(GetPaymentInput input, CancellationToken cancellationToken = default)
    {
        return paymentByIdQuery.Fetch(input.PaymentId, cancellationToken);
    }
}
