using FrituurApp.Inventory.Domain.Items;
using FrituurApp.Shared.Application.Contracts.Ports;
using Microsoft.Extensions.Logging;
using FrituurApp.Shared.Exceptions;
using FrituurApp.Inventory.Application.Contracts.Ports;

namespace FrituurApp.Inventory.Application.Items;

public sealed record DeleteItemInput(
    Guid Id
);

public sealed class DeleteItem(
    IInventoryUnitOfWork uow,
    ILogger<DeleteItem> logger
) : IUseCase<DeleteItemInput>
{

    async Task IUseCase<DeleteItemInput>.Execute(DeleteItemInput input)
    {
        logger.LogInformation($"Removing Item with id: {input.Id}");
        IItemRepository repo = uow.Repo<IItemRepository>();

        ItemId itemId = new(input.Id);

        Item? item = (await repo.ById(itemId)).OrElseThrow(() => new NotFoundException($"Movie with ID {input.Id} not found."));

        await repo.Remove(item);
        await uow.Do();
    }
}