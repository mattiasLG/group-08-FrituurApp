using FrituurApp.Inventory.Application.Contracts.Ports;
using FrituurApp.Inventory.Domain.Items;
using FrituurApp.Shared.Application.Contracts.Ports;
using FrituurApp.Shared.Exceptions;
using Microsoft.Extensions.Logging;

namespace FrituurApp.Inventory.Application.Items;

public sealed record DecreaseItemStockInput(
    Guid Id,
    int Amount
);

public sealed class DecreaseItemStock(
    IUnitOfWork uow,
    ILogger<DecreaseItemStock> logger
) : IUseCase<DecreaseItemStockInput, Guid>
{
    async public Task<Guid> Execute(DecreaseItemStockInput input)
    {
        logger.LogInformation("Updating Item from Inventory");

        IItemRepository repo = uow.Repo<IItemRepository>();

        ItemId itemId = new(input.Id);

        Item item = (await repo.ById(itemId))
            .OrElseThrow(() => new NotFoundException(
                $"Item with ID {input.Id} not found."
            ));

        item.DecreaseStock(input.Amount);

        await uow.Save<IItemRepository>(item);
        await uow.Do();

        logger.LogInformation($"Successfully decreased Item [{item.Id.Value}] stock [{item.StockQuantity.Amount}]");

        return item.Id.Value;
    }
}