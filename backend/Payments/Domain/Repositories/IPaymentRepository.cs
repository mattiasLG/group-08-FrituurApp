using FrituurApp.Payments.Domain.Entities;
using FrituurApp.Shared.Domain;

namespace FrituurApp.Payments.Domain.Repositories;

public interface IPaymentRepository : IRepository
{
    Task<Payment?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);

    Task AddAsync(Payment payment, CancellationToken cancellationToken = default);

    Task UpdateAsync(Payment payment, CancellationToken cancellationToken = default);
}
