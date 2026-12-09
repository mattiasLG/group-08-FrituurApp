namespace FrituurApp.Inventory.Application.Items;

/// <summary>Partial update: every field left <c>null</c> keeps its current value.</summary>
public sealed record UpdateItemInput(
    Guid Id,
    IReadOnlyDictionary<string, string>? Name = null,
    IReadOnlyDictionary<string, string>? Description = null,
    IReadOnlyDictionary<string, string>? Ingredients = null,
    decimal? Price = null,
    int? StockQuantity = null,
    int? LowStockThreshold = null,
    bool? IsAvailable = null,
    IReadOnlyList<string>? Allergens = null
);
