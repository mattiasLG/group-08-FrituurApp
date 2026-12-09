using FrituurApp.Payments.Domain.Payments;
using FrituurApp.Payments.Infrastructure.Persistence.EntityFramework.Configuration;
using FrituurApp.Shared.Infrastructure.Persistence.EntityFramework.Repositories;

namespace FrituurApp.Payments.Infrastructure.Persistence.EntityFramework.Repositories;

public sealed class PaymentRepository(PaymentsDbContext context)
    : EfCoreGenericRepository<Payment, PaymentId, PaymentsDbContext>(context), IPaymentRepository
{
}
