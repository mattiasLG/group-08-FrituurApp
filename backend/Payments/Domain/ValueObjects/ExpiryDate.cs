namespace FrituurApp.Payments.Domain.ValueObjects;

public sealed record ExpiryDate
{
    public int Month { get; }
    public int Year { get; }

    private ExpiryDate(int month, int year)
    {
        Month = month;
        Year = year;
    }

    public static ExpiryDate Create(int month, int year)
    {
        if (month is < 1 or > 12)
            throw new ArgumentOutOfRangeException(nameof(month), "Month must be between 1 and 12.");

        var today = DateOnly.FromDateTime(DateTime.UtcNow);
        var lastDayOfExpiryMonth = DateOnly
            .FromDateTime(new DateTime(year, month, 1))
            .AddMonths(1)
            .AddDays(-1);

        if (lastDayOfExpiryMonth < today)
            throw new ArgumentException("Card expiry date must be in the future.");

        return new ExpiryDate(month, year);
    }
}
