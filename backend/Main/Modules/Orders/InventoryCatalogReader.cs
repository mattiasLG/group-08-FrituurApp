
using FrituurApp.Inventory.Application.Contracts.Ports;
using FrituurApp.Orders.Application.DTOs;
using FrituurApp.Orders.Application.Ports;

namespace FrituurApp.Main.Modules.Orders;

public sealed class InventoryCatalogReader(
    IGetAllItems getAllItems) : ICatalogReader
{
    public async Task<IReadOnlyList<CatalogItemDto>> GetAllAsync(
        CancellationToken cancellationToken = default)
    {
        var items = await getAllItems.Fetch();

        return items.Select(MapToDto).ToList();
    }

    public async Task<CatalogItemDto?> GetByIdAsync(
        Guid itemId,
        CancellationToken cancellationToken = default)
    {
        var items = await getAllItems.Fetch();

        var item = items.FirstOrDefault(item => item.Id == itemId);

        return item is null ? null : MapToDto(item);
    }

    private static CatalogItemDto MapToDto(
        FrituurApp.Inventory.Application.Contracts.Data.ItemData item)
    {
        return new CatalogItemDto(
            item.Id,
            item.Name,
            item.Description,
            item.Ingredients,
            item.Price,
            item.Allergens,
            item.StockQuantity,
            item.IsAvailable);
    }
}
