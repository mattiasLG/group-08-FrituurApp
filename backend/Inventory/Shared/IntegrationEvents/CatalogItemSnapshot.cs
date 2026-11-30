namespace FrituurApp.Inventory.Shared.IntegrationEvents;

/// <summary>
/// What other modules (Orders/catalog) are allowed to know about an item.
/// Plain types only, so no Inventory.Domain reference is needed.
/// </summary>
public sealed record CatalogItemSnapshot(
    Guid ItemId,
    string Name,
    string Description,
    string Ingredients,
    decimal Price,
    IReadOnlyList<string> Allergens,
    int StockQuantity,
    bool IsOrderable);
