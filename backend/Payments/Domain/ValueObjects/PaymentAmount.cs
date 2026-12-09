namespace FrituurApp.Payments.Domain.ValueObjects;

public sealed record PaymentAmount
{
    public decimal Value { get; }

    private PaymentAmount(decimal value)
    {
        Value = value;
    }

    public static PaymentAmount Create(decimal value)
    {
        if (value <= 0)
            throw new ArgumentOutOfRangeException(nameof(value), "Payment amount must be greater than zero.");

        var rounded = decimal.Round(value, 2, MidpointRounding.AwayFromZero);
        if (rounded <= 0)
            throw new ArgumentOutOfRangeException(nameof(value), "Payment amount must be at least one cent.");

        return new PaymentAmount(rounded);
    }

    public override string ToString() => Value.ToString("0.00");
}
