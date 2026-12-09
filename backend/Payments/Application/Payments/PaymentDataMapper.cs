using FrituurApp.Payments.Application.Contracts.Data;
using FrituurApp.Payments.Domain.Payments;

namespace FrituurApp.Payments.Application.Payments;

internal static class PaymentDataMapper
{
    public static PaymentData ToData(this Payment payment) => new()
    {
        Id = payment.Id.Value,
        OrderId = payment.OrderId,
        Amount = payment.Amount.Value,
        Method = payment.Method.ToString(),
        Status = payment.Status.ToString()
    };
}
