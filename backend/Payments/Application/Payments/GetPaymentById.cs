using FrituurApp.Payments.Application.Contracts.Data;
using FrituurApp.Payments.Application.Contracts.Ports;
using FrituurApp.Shared.Application.Contracts.Ports;

namespace FrituurApp.Payments.Application.Payments;

public sealed record GetPaymentByIdInput(Guid PaymentId);

public sealed class GetPaymentById(
    IGetPaymentById getPaymentById
) : IUseCase<GetPaymentByIdInput, PaymentData>
{
    public Task<PaymentData> Execute(GetPaymentByIdInput input)
    {
        return getPaymentById.Fetch(input.PaymentId);
    }
}