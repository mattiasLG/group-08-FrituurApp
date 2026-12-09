using FrituurApp.Payments.Domain.ValueObjects;
using Microsoft.EntityFrameworkCore.Storage.ValueConversion;

namespace FrituurApp.Payments.Infrastructure.Persistence;

internal sealed class PaymentAmountConverter
    : ValueConverter<PaymentAmount, decimal>
{
    public PaymentAmountConverter()
        : base(
            amount => amount.Value,
            value => PaymentAmount.Create(value))
    {
    }
}
