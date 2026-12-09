using FrituurApp.Payments.Domain.Entities;
using FrituurApp.Payments.Domain.Repositories;
using Microsoft.EntityFrameworkCore;

namespace FrituurApp.Payments.Infrastructure.Persistence;

public sealed class EfCorePaymentRepository(PaymentsDbContext dbContext) : IPaymentRepository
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
        await dbContext.SaveChangesAsync(cancellationToken);
    }

    public async Task UpdateAsync(
        Payment payment,
        CancellationToken cancellationToken = default)
    {
        dbContext.Payments.Update(payment);
        await dbContext.SaveChangesAsync(cancellationToken);
    }
}
