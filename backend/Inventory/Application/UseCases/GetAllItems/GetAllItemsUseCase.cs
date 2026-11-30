using FrituurApp.Inventory.Application.Common;
using FrituurApp.Inventory.Application.DTOs;
using FrituurApp.Inventory.Domain.Repositories;

namespace FrituurApp.Inventory.Application.UseCases.GetAllItems;

public sealed class GetAllItemsUseCase(IItemRepository repository)
{
    public async Task<IReadOnlyList<ItemDto>> HandleAsync(GetAllItemsQuery query, CancellationToken cancellationToken = default)
    {
        var items = await repository.GetAllAsync(query.IncludeArchived, cancellationToken);
        return items.Select(i => i.ToDto()).ToList();
    }
}