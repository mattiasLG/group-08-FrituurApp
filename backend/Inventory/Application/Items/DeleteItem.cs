using FrituurApp.Inventory.Application.Contracts.Ports;
using FrituurApp.Inventory.Domain.Items;
using FrituurApp.Shared.Application.Contracts.Ports;
using Microsoft.Extensions.Logging;

namespace FrituurApp.Inventory.Application.Items;

public sealed record DeleteItemInput(
    Guid Id
);

public sealed class DeleteItem(
    IInventoryUnitOfWork uow,
    ILogger<DeleteItem> logger
) : IUseCase<DeleteItemInput>
{

    public async Task Execute(DeleteItemInput input, CancellationToken cancellationToken = default)
    {
        logger.LogInformation($"Removing Item with id: {input.Id}");
        ItemId itemId = new(input.Id);

        Item item = (await uow.Repo<IItemRepository>().ById(itemId, cancellationToken))
            .OrElseThrow(() => new FrituurApp.Shared.Exceptions.NotFoundException($"Item '{itemId.Value}' was not found."));

        await uow.Repo<IItemRepository>().Remove(item, cancellationToken);
        await uow.Do(cancellationToken);
    }
}
