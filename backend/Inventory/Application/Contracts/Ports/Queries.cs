using FrituurApp.Inventory.Application.Contracts.Data;

namespace FrituurApp.Inventory.Application.Contracts.Ports;

public interface IGetAllItems
{
    public Task<IReadOnlyList<ItemData>> Fetch();
}
