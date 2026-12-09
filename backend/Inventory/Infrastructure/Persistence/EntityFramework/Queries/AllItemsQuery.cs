using FrituurApp.Inventory.Application.Contracts.Data;
using FrituurApp.Inventory.Application.Contracts.Ports;
using FrituurApp.Inventory.Infrastructure.Persistence.EntityFramework.Configuration;
using Microsoft.EntityFrameworkCore;

namespace FrituurApp.Inventory.Infrastructure.Persistence.EntityFramework.Queries;

public sealed class AllItemsQuery(
    InventoryQueryDbContext context
) : IAllItemsQuery
{
    public async Task<IReadOnlyList<ItemData>> Fetch(CancellationToken cancellationToken = default)
    {
        return await context.Item.ToListAsync(cancellationToken);
    }
}
