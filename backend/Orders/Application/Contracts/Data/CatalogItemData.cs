namespace FrituurApp.Orders.Application.Contracts.Data;

/// <summary>What Orders knows about a sellable item. Filled by the catalog anti-corruption layer.</summary>
public sealed record CatalogItemData(
    Guid ItemId,
    IReadOnlyDictionary<string, string> Name,
    IReadOnlyDictionary<string, string> Description,
    IReadOnlyDictionary<string, string> Ingredients,
    decimal Price,
    IReadOnlyList<string> Allergens,
    int StockQuantity,
    bool IsOrderable);
