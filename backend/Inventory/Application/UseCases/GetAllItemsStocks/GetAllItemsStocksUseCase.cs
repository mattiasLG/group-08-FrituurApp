using FrituurApp.Inventory.Application.Common;
using FrituurApp.Inventory.Application.DTOs;
using FrituurApp.Inventory.Domain.Repositories;

namespace FrituurApp.Inventory.Application.UseCases.GetAllItemStocks;

public sealed class GetAllItemStocksUseCase(IItemRepository repository)
{
    public async Task<IReadOnlyList<ItemStockDto>> HandleAsync(GetAllItemStocksQuery query, CancellationToken cancellationToken = default)
    {
        var items = await repository.GetAllAsync(includeArchived: false, cancellationToken);
        return items.Select(i => i.ToStockDto()).ToList();
    }
}