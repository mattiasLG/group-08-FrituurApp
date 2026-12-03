using FrituurApp.Inventory.Domain.Enums;
using FrituurApp.Inventory.Domain.Items.DomainExceptions;
using FrituurApp.Shared.Domain;

namespace FrituurApp.Inventory.Domain.Items.ValueObjects;

public enum Language
{
    Nl,
    En
}

public sealed record LocalizedText : ValueObject
{
    public IReadOnlyDictionary<Language, string> Values { get; private init; }
        = new Dictionary<Language, string>();

    // Required by EF Core
    private LocalizedText()
    {
    }

    private LocalizedText(IReadOnlyDictionary<Language, string> values)
    {
        Values = values;
    }

    public static LocalizedText Create(
        IReadOnlyDictionary<Language, string> values)
    {
        ItemEventAsserts.EnsureLocalizedTextIsCorrect(values);

        return new LocalizedText(values);
    }

    public static LocalizedText Create(
    IReadOnlyDictionary<string, string> values)
    {

        IReadOnlyDictionary<Language, string> mapped = values
            .ToDictionary(
                kvp =>
                {
                    if (!Enum.TryParse<Language>(
                            kvp.Key,
                            true,
                            out Language language)
                        || !Enum.IsDefined(language))
                    {
                        throw new InvalidLanguageException(kvp.Key);
                    }

                    return language;
                },
                kvp => kvp.Value
            );

        return Create(mapped);
    }

    public string Get(Language language = Language.Nl)
        => Values[language];
}