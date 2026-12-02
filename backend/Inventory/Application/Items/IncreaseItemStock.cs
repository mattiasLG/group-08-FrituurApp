using FrituurApp.Inventory.Application.Contracts.Ports;
using FrituurApp.Inventory.Domain.Items;
using FrituurApp.Shared.Application.Contracts.Ports;
using Howestprime.Movies.Shared.Exceptions;
using Microsoft.Extensions.Logging;

namespace FrituurApp.Inventory.Application.Items;

public sealed record IncreaseItemStockInput(
    Guid Id,
    int Amount
);

public sealed class IncreaseItemStock(
    IUnitOfWork uow,
    ILogger logger
) : IUseCase<IncreaseItemStockInput, Guid>
{
    async public Task<Guid> Execute(IncreaseItemStockInput input)
    {
        logger.LogInformation("Updating Item from Inventory");

        IItemRepository repo = uow.Repo<IItemRepository>();

        ItemId itemId = new(input.Id);

        Item item = (await repo.ById(itemId))
            .OrElseThrow(() => new NotFoundException(
                $"Item with ID {input.Id} not found."
            ));

        item.IncreaseStock(input.Amount);

        await uow.Save<IItemRepository>(item);
        await uow.Do();

        logger.LogInformation($"Successfully increased Item [{item.Id.Value}] stock [{item.StockQuantity.Amount}]");

        return item.Id.Value;
    }
}