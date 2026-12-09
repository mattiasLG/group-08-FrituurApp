using FrituurApp.Inventory.Application.Contracts.Ports;
using FrituurApp.Inventory.Domain.Enums;
using FrituurApp.Inventory.Domain.Items;
using FrituurApp.Inventory.Domain.Items.ValueObjects;
using FrituurApp.Shared.Application.Contracts.Ports;
using Microsoft.Extensions.Logging;

namespace FrituurApp.Inventory.Application.Items;

public sealed record AddItemInput(
    IReadOnlyDictionary<string, string> Name,
    IReadOnlyDictionary<string, string> Description,
    IReadOnlyDictionary<string, string> Ingredients,
    decimal Price,
    int StockQuantity,
    int LowStockThreshold,
    bool IsAvailable,
    IReadOnlyList<string> Allergens
);

public sealed class AddItem(
    IInventoryUnitOfWork uow,
    ILogger<AddItem> logger
) : IUseCase<AddItemInput, Guid>
{
    async public Task<Guid> Execute(AddItemInput input, CancellationToken cancellationToken = default)
    {
        logger.LogInformation("Adding new Item to Inventory");

        LocalizedText name = LocalizedText.Create(input.Name);
        LocalizedText description = LocalizedText.Create(input.Description);
        LocalizedText Ingredients = LocalizedText.Create(input.Ingredients);

        Price price = Price.Create(input.Price);

        StockQuantity stockQuantity = StockQuantity.Create(
            input.StockQuantity
        );

        MinimumStockQuantity minimumStockQuantity = MinimumStockQuantity.Create(
            input.LowStockThreshold
        );

        List<Allergen> allergens = [.. input.Allergens.Select(a => Allergen.Create(a))];

        var item = Item.Create(
            name,
            description,
            Ingredients,
            price,
            stockQuantity,
            minimumStockQuantity,
            allergens,
            input.IsAvailable
        );

        await uow.Save<IItemRepository>(item, cancellationToken);
        await uow.Do(cancellationToken);

        logger.LogInformation("Item added to repo");

        return item.Id.Value;
    }
}
