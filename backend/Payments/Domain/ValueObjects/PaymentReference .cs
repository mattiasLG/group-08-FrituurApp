using FrituurApp.Shared.Domain;

namespace FrituurApp.Payments.Domain.ValueObjects;

public sealed record PaymentReference : ValueObject
{
    public string Value { get; }

    private PaymentReference(string value)
    {
        Value = value;
    }

    public static PaymentReference Create(string value)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(value);

        return new PaymentReference(value.Trim());
    }

    public override string ToString() => Value;
}