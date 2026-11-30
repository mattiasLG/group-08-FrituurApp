namespace FrituurApp.Payments.Domain.ValueObjects;

public sealed record Cvv
{
    public string Value { get; }

    private Cvv(string value)
    {
        Value = value;
    }

    public static Cvv Create(string value)
    {
        ArgumentNullException.ThrowIfNull(value);

        if (value.Length is not (3 or 4) ||
            value.Any(character => !char.IsDigit(character)))
        {
            throw new ArgumentException(
                "CVV must contain 3 or 4 digits.",
                nameof(value));
        }

        return new Cvv(value);
    }

    public override string ToString() => "****";
}
