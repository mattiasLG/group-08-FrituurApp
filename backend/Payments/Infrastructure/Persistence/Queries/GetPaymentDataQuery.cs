using FrituurApp.Payments.Application.Contracts.Data;
using FrituurApp.Payments.Application.Contracts.Ports;
using FrituurApp.Payments.Infrastructure.Persistence.Configuration;
using Microsoft.EntityFrameworkCore;

namespace FrituurApp.Payments.Infrastructure.Persistence.Queries;

public sealed class GetPaymentDataQuery(PaymentsQueryDbContext context) : IGetPayment
{
    public Task<PaymentData?> Fetch(
        Guid paymentId,
        CancellationToken cancellationToken = default)
    {
        return context.Payments
            .AsNoTracking()
            .FirstOrDefaultAsync(payment => payment.Id == paymentId, cancellationToken);
    }
}
