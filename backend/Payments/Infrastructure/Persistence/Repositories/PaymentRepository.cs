using FrituurApp.Payments.Domain.Entities;
using FrituurApp.Payments.Domain.Repositories;
using FrituurApp.Payments.Infrastructure.Persistence.Configuration;
using FrituurApp.Shared.Infrastructure.Persistence.EntityFramework.Repositories;
using Microsoft.EntityFrameworkCore;

namespace FrituurApp.Payments.Infrastructure.Persistence.Repositories;

public sealed class PaymentRepository(PaymentsDomainDbContext context) : EfCoreGenericRepository<Payment, PaymentId, PaymentsDomainDbContext>(context), IPaymentRepository
{

}