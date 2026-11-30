namespace FrituurApp.Orders.Application.DTOs;

public sealed record CatalogItemDto(
    Guid ItemId,
    string Name,
    string Description,
    string Ingredients,
    decimal Price,
    IReadOnlyList<string> Allergens,
    int StockQuantity,
    bool IsOrderable);
