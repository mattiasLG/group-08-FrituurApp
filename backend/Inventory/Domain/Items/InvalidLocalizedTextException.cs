using FrituurApp.Inventory.Domain.Items.ValueObjects;

namespace FrituurApp.Inventory.Domain.Items;

public sealed class InvalidLocalizedTextException(List<Language> missingLanguages) : ItemDomainException($"Missing localized text for: {string.Join(", ", missingLanguages)}")
{
}
