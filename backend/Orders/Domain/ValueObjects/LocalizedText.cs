using FrituurApp.Orders.Domain.Enums;

namespace FrituurApp.Orders.Domain.ValueObjects;

public sealed record LocalizedText
{
    public const Language DefaultLanguage = Language.Nl;

    private readonly Dictionary<Language, string> _values;

    public IReadOnlyDictionary<Language, string> Values => _values;

    private LocalizedText(Dictionary<Language, string> values)
    {
        _values = values;
    }

    public static LocalizedText Create(
        IReadOnlyDictionary<Language, string> values)
    {
        ArgumentNullException.ThrowIfNull(values);

        var cleaned = values
            .Where(v => !string.IsNullOrWhiteSpace(v.Value))
            .ToDictionary(v => v.Key, v => v.Value.Trim());

        if (!cleaned.ContainsKey(DefaultLanguage))
            throw new ArgumentException(
                "A Dutch translation is required.");

        return new LocalizedText(cleaned);
    }

    public static LocalizedText Create(string nl, string? en = null)
    {
        var values = new Dictionary<Language, string>
        {
            [Language.Nl] = nl
        };

        if (!string.IsNullOrWhiteSpace(en))
            values[Language.En] = en;

        return Create(values);
    }

    public string Get(Language language)
    {
        return _values.TryGetValue(language, out var value)
            ? value
            : _values[DefaultLanguage];
    }
}