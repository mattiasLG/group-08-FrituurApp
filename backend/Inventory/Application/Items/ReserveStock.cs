using FrituurApp.Inventory.Application.Contracts.Ports;
using FrituurApp.Inventory.Domain.Items;
using FrituurApp.Inventory.Domain.Items.Services;
using FrituurApp.Shared.Application.Contracts.Ports;
using FrituurApp.Shared.Exceptions;
using Microsoft.Extensions.Logging;

namespace FrituurApp.Inventory.Application.Items;

public sealed record CheckIfEnoughStockInput(
    Guid OrderId,
    IReadOnlyList<ItemInput> Items
);

public sealed record ItemInput(
    Guid Id,
    int Amount
);

public sealed class ReserveStock(
    IInventoryUnitOfWork uow,
    ILogger<UpdateItem> logger
) : IUseCase<CheckIfEnoughStockInput>
{
    public async Task Execute(CheckIfEnoughStockInput input)
    {

        logger.LogInformation("Checking if there is enough stock for an order");

        IItemRepository repo = uow.Repo<IItemRepository>();

        IReadOnlyList<(Item Item, int Amount)> itemsAndAmounts = (
            await Task.WhenAll(input.Items.Select(async x =>
            {
                Item item = (await repo.ById(new ItemId(x.Id)))
                    .OrElseThrow(() => new NotFoundException(
                        $"Item with ID {x.Id} not found."
                    ));

                return (Item: item, Amount: x.Amount);
            }))
        ).ToList().AsReadOnly();

        IReadOnlyList<Item> items = ReserveStockService.Reserve(itemsAndAmounts);

        foreach (Item item in items)
        {
            await uow.Save<IItemRepository>(item);
        }

        await uow.Do();

        logger.LogInformation("Stock Reserved");
    }
}