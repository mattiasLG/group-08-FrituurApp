using FrituurApp.Inventory.Application.Contracts.Ports;
using FrituurApp.Inventory.Domain.Items;
using FrituurApp.Shared.Application.Contracts.Ports;
using Microsoft.Extensions.Logging;

namespace FrituurApp.Inventory.Application.Items;

public sealed record IncreaseItemStockInput(
    Guid Id,
    int Amount
);

public sealed class IncreaseItemStock(
    IInventoryUnitOfWork uow,
    ILogger<IncreaseItemStock> logger
) : IUseCase<IncreaseItemStockInput>
{
    async public Task Execute(IncreaseItemStockInput input, CancellationToken cancellationToken = default)
    {
        logger.LogInformation("Updating Item from Inventory");

        ItemId itemId = new(input.Id);

        Item item = (await uow.Repo<IItemRepository>().ById(itemId, cancellationToken))
            .OrElseThrow(() => new FrituurApp.Shared.Exceptions.NotFoundException($"Item '{itemId.Value}' was not found."));

        item.IncreaseStock(input.Amount);

        await uow.Save<IItemRepository>(item, cancellationToken);
        await uow.Do(cancellationToken);

        logger.LogInformation($"Successfully increased Item [{item.Id.Value}] stock [{item.StockQuantity.Amount}]");
    }
}
