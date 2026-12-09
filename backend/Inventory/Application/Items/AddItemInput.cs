namespace FrituurApp.Inventory.Application.Items;

public sealed record AddItemInput(
    IReadOnlyDictionary<string, string> Name,
    IReadOnlyDictionary<string, string> Description,
    IReadOnlyDictionary<string, string> Ingredients,
    decimal Price,
    int StockQuantity,
    int LowStockThreshold,
    bool IsAvailable,
    IReadOnlyList<string> Allergens
);
