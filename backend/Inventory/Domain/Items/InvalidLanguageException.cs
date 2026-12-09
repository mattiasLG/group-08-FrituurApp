using FrituurApp.Inventory.Domain.Items.ValueObjects;

namespace FrituurApp.Inventory.Domain.Items;

public sealed class InvalidLanguageException(string language)
    : ItemDomainException(
        $"The language '{language}' is not supported. " +
        $"Supported languages: {string.Join(", ", Enum.GetNames<Language>())}."
    );
