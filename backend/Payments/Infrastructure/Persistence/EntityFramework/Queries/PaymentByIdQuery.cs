using Aornis;
using FrituurApp.Payments.Application.Contracts.Data;
using FrituurApp.Payments.Application.Contracts.Ports;
using FrituurApp.Payments.Infrastructure.Persistence.EntityFramework.Configuration;
using Microsoft.EntityFrameworkCore;

namespace FrituurApp.Payments.Infrastructure.Persistence.EntityFramework.Queries;

public sealed class PaymentByIdQuery(
    PaymentsQueryDbContext context
) : IPaymentByIdQuery
{
    public async Task<Optional<PaymentData>> Fetch(Guid paymentId, CancellationToken cancellationToken = default)
    {
        PaymentData? payment = await context.Payments
            .SingleOrDefaultAsync(payment => payment.Id == paymentId, cancellationToken);

        return Optional.Of(payment);
    }
}
