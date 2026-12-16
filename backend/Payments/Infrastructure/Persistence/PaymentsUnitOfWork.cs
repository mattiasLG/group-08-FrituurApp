using FrituurApp.Payments.Application.Ports;
using FrituurApp.Payments.Infrastructure.Persistence.Configuration;
using FrituurApp.Shared.Infrastructure.Persistence.EntityFramework;
using Microsoft.Extensions.Logging;

namespace FrituurApp.Payments.Infrastructure.Persistence;

public sealed class PaymentsUnitOfWork(
    PaymentsDomainDbContext dbContext,
    ILogger<PaymentsUnitOfWork> logger)
    : BaseEntityFrameworkUoW<PaymentsDomainDbContext>(dbContext, logger), IPaymentUnitOfWork
{
    public Task DoAsync(CancellationToken cancellationToken = default)
    {
        return dbContext.SaveChangesAsync(cancellationToken);
    }
}
