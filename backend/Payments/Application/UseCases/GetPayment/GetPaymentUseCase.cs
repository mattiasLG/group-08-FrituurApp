using FrituurApp.Payments.Domain.Entities;
using FrituurApp.Payments.Domain.Repositories;

namespace FrituurApp.Payments.Application.UseCases.GetPayment;

public sealed class GetPaymentUseCase(IPaymentRepository repository)
{
    public Task<Payment?> HandleAsync(
        GetPaymentQuery query,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(query);
        return repository.GetByIdAsync(query.PaymentId, cancellationToken);
    }
}
