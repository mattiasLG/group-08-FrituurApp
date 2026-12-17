using FrituurApp.Shared.Domain;
using FrituurApp.Payments.Domain.Entities;

namespace FrituurApp.Payments.Domain.Repositories;

public interface IPaymentRepository : IRepository<Payment, PaymentId>
{
}
