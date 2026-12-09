using FrituurApp.Inventory.Application.Contracts.Ports;
using FrituurApp.Inventory.Domain.Items;
using FrituurApp.Inventory.Domain.Items.ValueObjects;
using FrituurApp.Shared.Application.Contracts.Ports;
using FrituurApp.Shared.Exceptions;
using FrituurApp.Shared.Logging;
using Microsoft.Extensions.Logging;

namespace FrituurApp.Inventory.Application.Items;

public sealed class UpdateItem(
    IInventoryUnitOfWork uow,
    ILogger<UpdateItem> logger
) : IUseCase<UpdateItemInput, Guid>
{
    public async Task<Guid> Execute(UpdateItemInput input, CancellationToken cancellationToken = default)
    {
        ItemId itemId = new(input.Id);

        Item item = (await uow.Repo<IItemRepository>().ById(itemId, cancellationToken))
            .OrElseThrow(() => new NotFoundException($"Item '{itemId.Value}' was not found."));

        item.Update(
            input.Name is null ? null : LocalizedText.Create(input.Name),
            input.Description is null ? null : LocalizedText.Create(input.Description),
            input.Ingredients is null ? null : LocalizedText.Create(input.Ingredients),
            input.Price is null ? null : Price.Create(input.Price.Value),
            input.StockQuantity is null ? null : StockQuantity.Create(input.StockQuantity.Value),
            input.LowStockThreshold is null ? null : MinimumStockQuantity.Create(input.LowStockThreshold.Value),
            input.Allergens is null ? null : [.. input.Allergens.Select(Allergen.Create)],
            input.IsAvailable
        );

        await uow.Save<IItemRepository>(item, cancellationToken);
        await uow.Do(cancellationToken);

        logger.LogItemUpdated(item.Id.Value);

        return item.Id.Value;
    }
}
