using FrituurApp.Inventory.Application.Contracts.Data;
using FrituurApp.Inventory.Application.Contracts.Ports;
using FrituurApp.Orders.Application.Contracts.Data;
using FrituurApp.Orders.Application.Contracts.Ports;

namespace FrituurApp.Main.Modules.Orders;

/// <summary>Anti-corruption layer: translates the Inventory read model into what Orders needs.</summary>
public sealed class InventoryCatalogReader(
    IAllItemsQuery allItemsQuery
) : ICatalogReader
{
    public async Task<IReadOnlyList<CatalogItemData>> All(CancellationToken cancellationToken = default)
    {
        IReadOnlyList<ItemData> items = await allItemsQuery.Fetch(cancellationToken);

        return items.Select(ToCatalogItem).ToList();
    }

    private static CatalogItemData ToCatalogItem(ItemData item) =>
        new(
            item.Id,
            item.Name,
            item.Description,
            item.Ingredients,
            item.Price,
            item.Allergens,
            item.StockQuantity,
            item.IsAvailable);
}
