using FrituurApp.Inventory.Application.Contracts.Data;
using FrituurApp.Inventory.Application.Contracts.Ports;
using FrituurApp.Shared.Application.Contracts.Ports;

namespace FrituurApp.Inventory.Application.Items;

public sealed record GetAllItemsInput();

public sealed class GetAllItems(
    IGetAllItems getAllItems
) : IUseCase<GetAllItemsInput, IReadOnlyList<ItemData>>
{
    public Task<IReadOnlyList<ItemData>> Execute(GetAllItemsInput input, CancellationToken cancellationToken = default)
    {
        return getAllItems.Fetch();
    }
}