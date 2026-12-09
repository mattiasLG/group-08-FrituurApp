using FrituurApp.Shared.Domain;

namespace FrituurApp.Payments.Domain.Payments;

public interface IPaymentRepository : IRepository<Payment, PaymentId>
{
}
