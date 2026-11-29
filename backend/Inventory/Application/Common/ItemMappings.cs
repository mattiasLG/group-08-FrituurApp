using FrituurApp.Inventory.Application.DTOs;
using FrituurApp.Inventory.Domain.Entities;
using FrituurApp.Inventory.Shared.IntegrationEvents;

namespace FrituurApp.Inventory.Application.Common;

internal static class ItemMappings
{
    public static ItemDto ToDto(this Item item) => new(
        item.Id,
        LocalizedTextMapper.ToDictionary(item.Name),
        LocalizedTextMapper.ToDictionary(item.Description),
        LocalizedTextMapper.ToDictionary(item.Ingredients),
        item.Price.Amount,
        item.StockQuantity,
        item.LowStockThreshold,
        item.IsAvailable,
        item.IsLowStock,
        item.IsOrderable,
        item.IsArchived,
        AllergenNames(item));

    public static ItemStockDto ToStockDto(this Item item) => new(
        item.Id,
        LocalizedTextMapper.ToDictionary(item.Name),
        item.StockQuantity,
        item.LowStockThreshold,
        item.IsAvailable,
        item.IsLowStock,
        item.IsOrderable);

    public static CatalogItemSnapshot ToSnapshot(this Item item) => new(
        item.Id,
        LocalizedTextMapper.ToDictionary(item.Name),
        LocalizedTextMapper.ToDictionary(item.Description),
        LocalizedTextMapper.ToDictionary(item.Ingredients),
        item.Price.Amount,
        AllergenNames(item),
        item.StockQuantity,
        item.IsOrderable);

    private static IReadOnlyList<string> AllergenNames(Item item) =>
        item.Allergens.Select(a => a.ToString()).OrderBy(a => a).ToList();
}