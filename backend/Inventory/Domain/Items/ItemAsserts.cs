using FrituurApp.Inventory.Domain.Items.ValueObjects;

namespace FrituurApp.Inventory.Domain.Items;

public static class ItemAsserts
{
    
    public static void EnsureLocalizedTextIsCorrect(IReadOnlyDictionary<Language, string> text)
    {
        ArgumentNullException.ThrowIfNull(text);

        List<Language> missingLanguages = Enum.GetValues<Language>()
            .Except(text.Keys)
            .ToList();

        if (missingLanguages.Count > 0)
        {
            throw new InvalidLocalizedTextException(missingLanguages);
        }
    }
}
