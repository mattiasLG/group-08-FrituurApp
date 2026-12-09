using FrituurApp.Inventory.Application.Contracts.Ports;
using FrituurApp.Inventory.Domain.Items;
using FrituurApp.Inventory.Domain.Items.ValueObjects;
using FrituurApp.Shared.Application.Contracts.Ports;
using FrituurApp.Shared.Logging;
using Microsoft.Extensions.Logging;

namespace FrituurApp.Inventory.Application.Items;

public sealed class AddItem(
    IInventoryUnitOfWork uow,
    ILogger<AddItem> logger
) : IUseCase<AddItemInput, Guid>
{
    public async Task<Guid> Execute(AddItemInput input, CancellationToken cancellationToken = default)
    {
        Item item = Item.Create(
            LocalizedText.Create(input.Name),
            LocalizedText.Create(input.Description),
            LocalizedText.Create(input.Ingredients),
            Price.Create(input.Price),
            StockQuantity.Create(input.StockQuantity),
            MinimumStockQuantity.Create(input.LowStockThreshold),
            [.. input.Allergens.Select(Allergen.Create)],
            input.IsAvailable
        );

        await uow.Save<IItemRepository>(item, cancellationToken);
        await uow.Do(cancellationToken);

        logger.LogItemAdded(item.Id.Value);

        return item.Id.Value;
    }
}
