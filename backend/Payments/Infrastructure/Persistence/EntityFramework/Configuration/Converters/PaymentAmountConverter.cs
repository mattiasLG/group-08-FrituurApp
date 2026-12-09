using FrituurApp.Payments.Domain.Payments.ValueObjects;
using Microsoft.EntityFrameworkCore.Storage.ValueConversion;

namespace FrituurApp.Payments.Infrastructure.Persistence.EntityFramework.Configuration.Converters;

internal sealed class PaymentAmountConverter() : ValueConverter<PaymentAmount, decimal>(
    amount => amount.Value,
    value => PaymentAmount.Create(value)
);
