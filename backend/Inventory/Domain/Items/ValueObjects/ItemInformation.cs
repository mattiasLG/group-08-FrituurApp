using FrituurApp.Inventory.Domain.Items.DomainExceptions;
using FrituurApp.Shared.Domain;

namespace FrituurApp.Inventory.Domain.Items.ValueObjects;

public sealed record ItemInformation(LocalizedText Name, LocalizedText Description, LocalizedText Ingrediants) : ValueObject
{
    public static ItemInformation Create(
        LocalizedText name,
        LocalizedText description,
        LocalizedText ingrediants
    )
    {
        return new ItemInformation(name, description, ingrediants);
    }

    public string GetName(Language language) => Name.Get(language);
    public string GetDescription(Language language) => Description.Get(language);
    public string GetIngrediants(Language language) => Ingrediants.Get(language);
}