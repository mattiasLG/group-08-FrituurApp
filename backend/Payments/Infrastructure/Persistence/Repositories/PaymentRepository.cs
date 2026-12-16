using FrituurApp.Payments.Domain.Entities;
using FrituurApp.Payments.Domain.Repositories;
using FrituurApp.Payments.Infrastructure.Persistence.Configuration;
using Microsoft.EntityFrameworkCore;

namespace FrituurApp.Payments.Infrastructure.Persistence.Repositories;

public sealed class PaymentRepository(PaymentsDomainDbContext dbContext) : IPaymentRepository
{
    public Task<Payment?> GetByIdAsync(
        Guid id,
        CancellationToken cancellationToken = default)
    {
        return dbContext.Payments.FirstOrDefaultAsync(
            payment => payment.Id == id,
            cancellationToken);
    }

    public async Task AddAsync(
        Payment payment,
        CancellationToken cancellationToken = default)
    {
        await dbContext.Payments.AddAsync(payment, cancellationToken);
    }

    public Task UpdateAsync(
        Payment payment,
        CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();
        dbContext.Payments.Update(payment);
        return Task.CompletedTask;
    }
}
