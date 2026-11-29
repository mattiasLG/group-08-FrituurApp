using FrituurApp.Inventory.Domain.Enums;

namespace FrituurApp.Inventory.Application.UseCases.AddItem;

/// <summary>Name/Description/Ingredients: language code ("nl", "en") to text. "nl" is required.</summary>
public sealed record AddItemCommand(
    IReadOnlyDictionary<string, string> Name,
    IReadOnlyDictionary<string, string> Description,
    IReadOnlyDictionary<string, string> Ingredients,
    decimal Price,
    int StockQuantity,
    IReadOnlyCollection<Allergen> Allergens,
    int? LowStockThreshold = null);