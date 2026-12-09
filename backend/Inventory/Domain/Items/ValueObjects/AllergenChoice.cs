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
