using FrituurApp.Payments.Application.Contracts.Ports;
using FrituurApp.Payments.Domain.Payments;
using FrituurApp.Payments.Infrastructure.Persistence.EntityFramework.Configuration;
using FrituurApp.Shared.Infrastructure.Persistence.EntityFramework.Repositories;

namespace FrituurApp.Payments.Infrastructure.Persistence.EntityFramework;

public sealed class PaymentsUnitOfWork : EfCoreUnitOfWork<PaymentsDbContext>, IPaymentsUnitOfWork
{
    public PaymentsUnitOfWork(PaymentsDbContext context, IPaymentRepository paymentRepository) : base(context)
    {
        Register(paymentRepository);
    }
}
