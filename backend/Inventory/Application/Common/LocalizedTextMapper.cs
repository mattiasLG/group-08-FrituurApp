using FrituurApp.Inventory.Domain.Enums;
using FrituurApp.Inventory.Domain.Exceptions;
using FrituurApp.Inventory.Domain.ValueObjects;

namespace FrituurApp.Inventory.Application.Common;

/// <summary>
/// Converts between the language codes used by the frontend (i18next: "nl", "en")
/// and the domain's LocalizedText.
/// </summary>
internal static class LocalizedTextMapper
{
    public static LocalizedText ToLocalizedText(IReadOnlyDictionary<string, string> values)
    {
        var parsed = new Dictionary<Language, string>();

        foreach (var (code, text) in values)
        {
            if (!Enum.TryParse<Language>(code, ignoreCase: true, out var language) || !Enum.IsDefined(language))
                throw new InventoryDomainException($"Unknown language '{code}'.");

            parsed[language] = text;
        }

        return LocalizedText.Create(parsed);
    }

    public static Dictionary<string, string> ToDictionary(LocalizedText text) =>
        text.Values.ToDictionary(
            kv => kv.Key.ToString().ToLowerInvariant(),
            kv => kv.Value);
}