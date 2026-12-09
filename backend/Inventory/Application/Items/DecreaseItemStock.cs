using FrituurApp.Inventory.Application.Contracts.Ports;
using FrituurApp.Inventory.Domain.Items;
using FrituurApp.Shared.Application.Contracts.Ports;
using Microsoft.Extensions.Logging;

namespace FrituurApp.Inventory.Application.Items;

public sealed record DecreaseItemStockInput(
    Guid Id,
    int Amount
);

public sealed class DecreaseItemStock(
    IInventoryUnitOfWork uow,
    ILogger<DecreaseItemStock> logger
) : IUseCase<DecreaseItemStockInput>
{
    async public Task Execute(DecreaseItemStockInput input)
    {
        logger.LogInformation("Updating Item from Inventory");

        ItemId itemId = new(input.Id);

        Item item = await uow.GetItemAsync(itemId);

        item.DecreaseStock(input.Amount);

        await uow.SaveItemAsync(item);
        await uow.SaveChangesAsync();

        logger.LogInformation($"Successfully decreased Item [{item.Id.Value}] stock [{item.StockQuantity.Amount}]");
    }
}
