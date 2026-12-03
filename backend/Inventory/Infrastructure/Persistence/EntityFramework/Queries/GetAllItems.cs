using FrituurApp.Inventory.Application.Contracts.Data;
using FrituurApp.Inventory.Application.Contracts.Ports;
using FrituurApp.Inventory.Infrastructure.Persistence.EntityFramework.Configuration;
using Microsoft.EntityFrameworkCore;

namespace FrituurApp.Inventory.Infrastructure.Persistence.EntityFramework.Queries;

public sealed class GetAllItemsQuery(
    InventoryQueryDbContext context
) : IGetAllItems
{
    public async Task<IReadOnlyList<ItemData>> Fetch()
    {
        return await context.Item
                .AsNoTracking()
                .ToListAsync();
    }
}