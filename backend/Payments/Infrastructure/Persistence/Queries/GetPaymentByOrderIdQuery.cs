using FrituurApp.Payments.Application.Contracts.Data;
using FrituurApp.Payments.Application.Contracts.Ports;
using FrituurApp.Payments.Infrastructure.Persistence.Configuration;
using Microsoft.EntityFrameworkCore;

namespace FrituurApp.Payments.Infrastructure.Persistence.Queries;

public sealed class GetPaymentByOrderIdQuery(
    PaymentsQueryDbContext context
) : IGetPaymentByOrderId
{
    public async Task<PaymentData> Fetch(Guid OrderId)
    {
        return await context.Payments
                .AsNoTracking()
                .Where(x => x.OrderId == OrderId)
                .FirstAsync();
    }
}
