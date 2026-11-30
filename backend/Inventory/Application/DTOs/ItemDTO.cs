namespace FrituurApp.Inventory.Application.DTOs;

/// <summary>
/// Full item for the admin. Name/Description/Ingredients contain all translations
/// keyed by lowercase language code ("nl", "en"). Allergens are enum names (i18n keys).
/// </summary>
public sealed record ItemDto(
    Guid Id,
    IReadOnlyDictionary<string, string> Name,
    IReadOnlyDictionary<string, string> Description,
    IReadOnlyDictionary<string, string> Ingredients,
    decimal Price,
    int StockQuantity,
    int LowStockThreshold,
    bool IsAvailable,
    bool IsLowStock,
    bool IsOrderable,
    bool IsArchived,
    IReadOnlyList<string> Allergens);