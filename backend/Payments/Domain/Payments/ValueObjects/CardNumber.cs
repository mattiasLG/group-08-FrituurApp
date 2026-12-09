namespace FrituurApp.Payments.Domain.Payments.ValueObjects;

public sealed record CardNumber
{
    public string Value { get; }

    private CardNumber(string value)
    {
        Value = value;
    }

    public static CardNumber Create(string value)
    {
        ArgumentNullException.ThrowIfNull(value);

        var normalized = value.Replace(" ", string.Empty).Replace("-", string.Empty);
        if (normalized.Length is < 12 or > 19 ||
            normalized.Any(character => !char.IsDigit(character)))
        {
            throw new PaymentDomainException(
                "Card number must contain 12 to 19 digits.");
        }

        return new CardNumber(normalized);
    }

    public override string ToString() =>
        $"**** **** **** {Value[^4..]}";
}
