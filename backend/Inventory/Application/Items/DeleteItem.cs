using FrituurApp.Inventory.Application.Contracts.Ports;
using FrituurApp.Inventory.Domain.Items;
using FrituurApp.Shared.Application.Contracts.Ports;
using Microsoft.Extensions.Logging;
using Howestprime.Movies.Shared.Exceptions;

namespace FrituurApp.Inventory.Application.Items;

public sealed record DeleteItemInput(
    Guid Id
);

public sealed class DeleteItem(
    IUnitOfWork uow,
    ILogger logger
) : IUseCase<DeleteItemInput, Guid>
{
    async public Task<Guid> Execute(DeleteItemInput input)
    {
        logger.LogInformation($"Removing Item with id: {input.Id}");
        IItemRepository repo = uow.Repo<IItemRepository>();

        ItemId itemId = new(input.Id);

        Item? item = (await repo.ById(itemId)).OrElseThrow(() => new NotFoundException($"Movie with ID {input.Id} not found."));

        await repo.Remove(item);
        await uow.Do();

        return item.Id.Value;
    }
}