using FrituurApp.Payments.Application.Contracts.Data;
using FrituurApp.Payments.Application.Contracts.Ports;
using FrituurApp.Payments.Infrastructure.Persistence.Configuration;
using Microsoft.EntityFrameworkCore;

namespace FrituurApp.Payments.Infrastructure.Persistence.Queries;

public sealed class GetPatmentByIdQuery(
    PaymentsQueryDbContext context
) : IGetPaymentById
{
    public async Task<PaymentData> Fetch(Guid paymentId)
    {
        return await context.Payments
                .AsNoTracking()
                .Where(x => x.Id == paymentId)
                .FirstAsync();
    }
}
