using FrituurApp.Payments.Domain.Payments;
using FrituurApp.Payments.Domain.Payments.ValueObjects;

namespace FrituurApp.Payments.Domain.Tests;

internal static class TestPayments
{
    public static Payment Credit() =>
        Payment.Create(
            Guid.NewGuid(),
            PaymentMethod.Credit,
            PaymentAmount.Create(12.50m),
            CardNumber.Create("4111111111111111"),
            Cvv.Create("123"),
            ExpiryDate.Create(12, 2099));
}
