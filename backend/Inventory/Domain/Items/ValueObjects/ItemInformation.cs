using FrituurApp.Inventory.Domain.Items.DomainExceptions;
using FrituurApp.Shared.Domain;

namespace FrituurApp.Inventory.Domain.Items.ValueObjects;

public sealed record ItemInformation : ValueObject
{
    public LocalizedText Name { get; private init; }
    public LocalizedText Description { get; private init; }
    public LocalizedText Ingredients { get; private init; }

    // EF Core constructor
    private ItemInformation()
    {
    }

    private ItemInformation(
        LocalizedText name,
        LocalizedText description,
        LocalizedText Ingredients)
    {
        Name = name;
        Description = description;
        Ingredients = Ingredients;
    }

    public static ItemInformation Create(
        LocalizedText name,
        LocalizedText description,
        LocalizedText Ingredients)
    {
        return new ItemInformation(name, description, Ingredients);
    }

    public string GetName(Language language) => Name.Get(language);
    public string GetDescription(Language language) => Description.Get(language);
    public string GetIngredients(Language language) => Ingredients.Get(language);
}