using FrituurApp.Inventory.Domain.Enums;

namespace FrituurApp.Inventory.Application.UseCases.UpdateItem;

public sealed record UpdateItemCommand(
    Guid Id,
    IReadOnlyDictionary<string, string> Name,
    IReadOnlyDictionary<string, string> Description,
    IReadOnlyDictionary<string, string> Ingredients,
    decimal Price,
    int StockQuantity,
    bool IsAvailable,
    IReadOnlyCollection<Allergen> Allergens,
    int? LowStockThreshold = null);