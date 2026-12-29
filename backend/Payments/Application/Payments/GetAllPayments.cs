using FrituurApp.Payments.Application.Contracts.Data;
using FrituurApp.Payments.Application.Contracts.Ports;
using FrituurApp.Shared.Application.Contracts.Ports;

namespace FrituurApp.Payments.Application.Payments;

public sealed record GetAllPaymentsInput();

public sealed class GetAllPayments(
    IGetAllPayments getAllPayments
) : IUseCase<GetAllPaymentsInput, IReadOnlyList<PaymentData>>
{
    public Task<IReadOnlyList<PaymentData>> Execute(GetAllPaymentsInput input)
    {
        return getAllPayments.Fetch();
    }
}