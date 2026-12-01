namespace FrituurApp.Inventory.Shared.IntegrationEvents;

/// <summary>
/// What other modules (Orders/catalog) are allowed to know about an item.
/// Plain types only, so no Inventory.Domain reference is needed.
/// Language keys are lowercase codes: "nl", "en".
/// </summary>
public sealed record CatalogItemSnapshot(
    Guid ItemId,
    IReadOnlyDictionary<string, string> Name,
    IReadOnlyDictionary<string, string> Description,
    IReadOnlyDictionary<string, string> Ingredients,
    decimal Price,
    IReadOnlyList<string> Allergens,
    int StockQuantity,
    bool IsOrderable);