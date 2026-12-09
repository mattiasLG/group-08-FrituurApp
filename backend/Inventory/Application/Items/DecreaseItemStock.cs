using FrituurApp.Inventory.Application.Contracts.Ports;
using FrituurApp.Inventory.Domain.Items;
using FrituurApp.Shared.Application.Contracts.Ports;
using FrituurApp.Shared.Exceptions;
using FrituurApp.Shared.Logging;
using Microsoft.Extensions.Logging;

namespace FrituurApp.Inventory.Application.Items;

public sealed class DecreaseItemStock(
    IInventoryUnitOfWork uow,
    ILogger<DecreaseItemStock> logger
) : IUseCase<DecreaseItemStockInput>
{
    public async Task Execute(DecreaseItemStockInput input, CancellationToken cancellationToken = default)
    {
        ItemId itemId = new(input.Id);

        Item item = (await uow.Repo<IItemRepository>().ById(itemId, cancellationToken))
            .OrElseThrow(() => new NotFoundException($"Item '{itemId.Value}' was not found."));

        item.DecreaseStock(input.Amount);

        await uow.Save<IItemRepository>(item, cancellationToken);
        await uow.Do(cancellationToken);

        logger.LogItemStockChanged(item.Id.Value, item.StockQuantity.Amount);
    }
}
