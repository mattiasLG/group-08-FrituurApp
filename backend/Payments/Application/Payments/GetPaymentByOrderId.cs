using FrituurApp.Payments.Application.Contracts.Data;
using FrituurApp.Payments.Application.Contracts.Ports;
using FrituurApp.Shared.Application.Contracts.Ports;

namespace FrituurApp.Payments.Application.Payments;

public sealed record GetPaymentByOrderIdInput(Guid OrderId);

public sealed class GetPaymentByOrderId(
    IGetPaymentById getPaymentById
) : IUseCase<GetPaymentByOrderIdInput, PaymentData>
{
    public Task<PaymentData> Execute(GetPaymentByOrderIdInput input)
    {
        return getPaymentById.Fetch(input.OrderId);
    }
}