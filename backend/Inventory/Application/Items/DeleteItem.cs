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

    async Task IUseCase<DeleteItemInput>.Execute(DeleteItemInput input)
    {
        logger.LogInformation($"Removing Item with id: {input.Id}");
        ItemId itemId = new(input.Id);

        Item item = await uow.GetItemAsync(itemId);

        await uow.RemoveItemAsync(item);
        await uow.SaveChangesAsync();
    }
}
