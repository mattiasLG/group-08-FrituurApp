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
    async public Task Execute(IncreaseItemStockInput input)
    {
        logger.LogInformation("Updating Item from Inventory");

        ItemId itemId = new(input.Id);

        Item item = await uow.GetItemAsync(itemId);

        item.IncreaseStock(input.Amount);

        await uow.SaveItemAsync(item);
        await uow.SaveChangesAsync();

        logger.LogInformation($"Successfully increased Item [{item.Id.Value}] stock [{item.StockQuantity.Amount}]");
    }
}
