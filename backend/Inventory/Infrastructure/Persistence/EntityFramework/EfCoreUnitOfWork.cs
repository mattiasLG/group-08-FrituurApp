using FrituurApp.Inventory.Application.Contracts.Ports;
using FrituurApp.Inventory.Domain.Items;
using FrituurApp.Shared.Exceptions;
using FrituurApp.Inventory.Infrastructure.Persistence.EntityFramework.Configuration;

namespace FrituurApp.Inventory.Infrastructure.Persistence.EntityFramework;

public sealed class EntityFrameworkUoW (
    InventoryDomainDbContext dbContext,
    IItemRepository repository
) : IInventoryUnitOfWork
{
    public async Task<Item> GetItemAsync(ItemId id, CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();
        return (await repository.ById(id))
            .OrElseThrow(() => new NotFoundException($"Item with ID {id.Value} not found."));
    }

    public Task SaveItemAsync(Item item) => repository.Save(item);

    public Task RemoveItemAsync(Item item) => repository.Remove(item);

    public async Task SaveChangesAsync(CancellationToken cancellationToken = default) =>
        await dbContext.SaveChangesAsync(cancellationToken);
}
