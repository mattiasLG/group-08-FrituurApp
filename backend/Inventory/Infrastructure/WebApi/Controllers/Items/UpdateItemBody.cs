namespace FrituurApp.Inventory.Infrastructure.WebApi.Controllers.Items;

public record UpdateItemBody
(
    IReadOnlyDictionary<string, string>? Name,
    IReadOnlyDictionary<string, string>? Description,
    IReadOnlyDictionary<string, string>? Ingredients,
    decimal? Price,
    int? StockQuantity,
    int? LowStockThreshold,
    bool? IsAvailable,
    IReadOnlyList<string>? Allergens
);
