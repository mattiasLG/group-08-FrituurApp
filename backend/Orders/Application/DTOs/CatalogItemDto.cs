namespace FrituurApp.Orders.Application.DTOs;

public sealed record CatalogItemDto(
    Guid ItemId,
    IReadOnlyDictionary<string, string> Name,
    IReadOnlyDictionary<string, string> Description,
    IReadOnlyDictionary<string, string> Ingredients,
    decimal Price,
    IReadOnlyList<string> Allergens,
    int StockQuantity,
    bool IsOrderable);