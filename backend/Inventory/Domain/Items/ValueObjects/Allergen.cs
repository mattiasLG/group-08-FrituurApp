using FrituurApp.Inventory.Domain.Items.DomainExceptions;
using FrituurApp.Shared.Domain;

namespace FrituurApp.Inventory.Domain.Items.ValueObjects;

/// <summary>
/// The 14 allergens that must be declared in the EU (Regulation 1169/2011).
/// Display names live in the i18n layer, keyed by the enum name.
/// </summary>

public enum AllergenChoice
{
    Gluten,
    Crustaceans,
    Eggs,
    Fish,
    Peanuts,
    Soybeans,
    Milk,
    Nuts,
    Celery,
    Mustard,
    Sesame,
    Sulphites,
    Lupin,
    Molluscs
}

public sealed record Allergen(AllergenChoice AllergenChoice) : ValueObject
{
    public static Allergen Create(string choice)
    {
        return choice switch
        {
            nameof(AllergenChoice.Gluten) => Gluten(),
            nameof(AllergenChoice.Crustaceans) => Crustaceans(),
            nameof(AllergenChoice.Eggs) => Eggs(),
            nameof(AllergenChoice.Fish) => Fish(),
            nameof(AllergenChoice.Peanuts) => Peanuts(),
            nameof(AllergenChoice.Soybeans) => Soybeans(),
            nameof(AllergenChoice.Milk) => Milk(),
            nameof(AllergenChoice.Nuts) => Nuts(),
            nameof(AllergenChoice.Celery) => Celery(),
            nameof(AllergenChoice.Mustard) => Mustard(),
            nameof(AllergenChoice.Sesame) => Sesame(),
            nameof(AllergenChoice.Sulphites) => Sulphites(),
            nameof(AllergenChoice.Lupin) => Lupin(),
            nameof(AllergenChoice.Molluscs) => Molluscs(),
            _ => throw new InvalidItemAllergensChoiceException(choice)
        };
    }

    public static Allergen Gluten() =>
        new(AllergenChoice.Gluten);

    public static Allergen Crustaceans() =>
        new(AllergenChoice.Crustaceans);

    public static Allergen Eggs() =>
        new(AllergenChoice.Eggs);

    public static Allergen Fish() =>
        new(AllergenChoice.Fish);

    public static Allergen Peanuts() =>
        new(AllergenChoice.Peanuts);

    public static Allergen Soybeans() =>
        new(AllergenChoice.Soybeans);

    public static Allergen Milk() =>
        new(AllergenChoice.Milk);

    public static Allergen Nuts() =>
        new(AllergenChoice.Nuts);

    public static Allergen Celery() =>
        new(AllergenChoice.Celery);

    public static Allergen Mustard() =>
        new(AllergenChoice.Mustard);

    public static Allergen Sesame() =>
        new(AllergenChoice.Sesame);

    public static Allergen Sulphites() =>
        new(AllergenChoice.Sulphites);

    public static Allergen Lupin() =>
        new(AllergenChoice.Lupin);

    public static Allergen Molluscs() =>
        new(AllergenChoice.Molluscs);
}

