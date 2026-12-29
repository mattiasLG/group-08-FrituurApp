using FrituurApp.Payments.Application.Contracts.Data;
using FrituurApp.Payments.Application.Contracts.Ports;
using FrituurApp.Payments.Infrastructure.Persistence.Configuration;
using Microsoft.EntityFrameworkCore;

namespace FrituurApp.Payments.Infrastructure.Persistence.Queries;

public sealed class GetAllPatmentsQuery(
    PaymentsQueryDbContext context
) : IGetAllPayments
{
    async Task<IReadOnlyList<PaymentData>> IGetAllPayments.Fetch()
    {
        return await context.Payments
                .AsNoTracking()
                .ToListAsync();
    }
}
