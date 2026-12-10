using FrituurApp.Inventory.Domain.Enums;
using FrituurApp.Inventory.Domain.Items;
using FrituurApp.Inventory.Domain.Items.ValueObjects;
using FrituurApp.Shared.Application.Contracts.Ports;
using Microsoft.Extensions.Logging;
using FrituurApp.Shared.Domain.ValueObjects;
using FrituurApp.Inventory.Application.Contracts.Ports;

namespace FrituurApp.Inventory.Application.Items;

public sealed record AddItemInput(
    AddItemEnglish English,
    AddItemDutch Dutch,
    decimal Price,
    int StockQuantity,
    int LowStockThreshold,
    bool IsAvailable,
    IReadOnlyList<string> Allergens
);

public record AddItemEnglish(
    string Name,
    string Description,
    string Ingredients
);

public record AddItemDutch(
    string Name,
    string Description,
    string Ingredients
);

public sealed class AddItem(
    IInventoryUnitOfWork uow,
    ILogger<AddItem> logger
) : IUseCase<AddItemInput, Guid>
{
    async public Task<Guid> Execute(AddItemInput input)
    {
        logger.LogInformation("Adding new Item to Inventory");

        LocalizedText name = LocalizedText.Create(new Dictionary<Language, string>
        {
            {Language.En, input.English.Name},
            {Language.Nl, input.Dutch.Name},
        });
        LocalizedText description = LocalizedText.Create(new Dictionary<Language, string>
        {
            {Language.En, input.English.Description},
            {Language.Nl, input.Dutch.Description},
        });
        LocalizedText Ingredients = LocalizedText.Create(new Dictionary<Language, string>
        {
            {Language.En, input.English.Ingredients},
            {Language.Nl, input.Dutch.Ingredients},
        });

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

        await uow.Save<IItemRepository>(item);
        await uow.Do();

        logger.LogInformation("Item added to repo");

        return item.Id.Value;
    }
}