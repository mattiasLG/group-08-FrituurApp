using FrituurApp.Inventory.Application.Contracts.Ports;
using FrituurApp.Inventory.Domain.Enums;
using FrituurApp.Inventory.Domain.Items;
using FrituurApp.Inventory.Domain.Items.ValueObjects;
using FrituurApp.Shared.Application.Contracts.Ports;
using FrituurApp.Shared.Domain.ValueObjects;
using FrituurApp.Shared.Exceptions;
using Microsoft.Extensions.Logging;

namespace FrituurApp.Inventory.Application.Items;



public sealed record UpdateItemInput(
    Guid Id,
    UpdateItemEnglish? English = null,
    UpdateItemDutch? Dutch = null,
    decimal? Price = null,
    int? StockQuantity = null,
    int? LowStockThreshold = null,
    bool? IsAvailable = null,
    IReadOnlyList<string>? Allergens = null
);

public record UpdateItemEnglish(
    string Name,
    string Description,
    string Ingredients
);

public record UpdateItemDutch(
    string Name,
    string Description,
    string Ingredients
);

public sealed class UpdateItem(
    IInventoryUnitOfWork uow,
    ILogger<UpdateItem> logger
) : IUseCase<UpdateItemInput, Guid>
{
    public async Task<Guid> Execute(UpdateItemInput input)
    {
        logger.LogInformation("Updating Item from Inventory");

        IItemRepository repo = uow.Repo<IItemRepository>();

        ItemId itemId = new(input.Id);

        Item item = (await repo.ById(itemId))
            .OrElseThrow(() => new NotFoundException(
                $"Item with ID {input.Id} not found."
            ));

        // Update localized name.
        LocalizedText? name = null;
        if (input.English is not null || input.Dutch is not null)
        {
            Dictionary<Language, string> translations = new();

            if (input.English is not null)
                translations.Add(Language.En, input.English.Name);

            if (input.Dutch is not null)
                translations.Add(Language.Nl, input.Dutch.Name);

            name = LocalizedText.Create(translations);
        }

        // Update localized description.
        LocalizedText? description = null;
        if (input.English is not null || input.Dutch is not null)
        {
            Dictionary<Language, string> translations = new();

            if (input.English is not null)
                translations.Add(Language.En, input.English.Description);

            if (input.Dutch is not null)
                translations.Add(Language.Nl, input.Dutch.Description);

            description = LocalizedText.Create(translations);
        }

        // Update localized ingredients.
        LocalizedText? ingredients = null;
        if (input.English is not null || input.Dutch is not null)
        {
            Dictionary<Language, string> translations = new();

            if (input.English is not null)
                translations.Add(Language.En, input.English.Ingredients);

            if (input.Dutch is not null)
                translations.Add(Language.Nl, input.Dutch.Ingredients);

            ingredients = LocalizedText.Create(translations);
        }

        // Update price.
        Price? price = input.Price.HasValue
            ? Price.Create(input.Price.Value)
            : null;

        // Update stock quantity.
        StockQuantity? stockQuantity = input.StockQuantity.HasValue
            ? StockQuantity.Create(input.StockQuantity.Value)
            : null;

        // Update minimum stock quantity.
        MinimumStockQuantity? minimumStockQuantity =
            input.LowStockThreshold.HasValue
                ? MinimumStockQuantity.Create(input.LowStockThreshold.Value)
                : null;

        // Update allergens.
        List<Allergen>? allergens = input.Allergens is not null
            ? [.. input.Allergens.Select(Allergen.Create)]
            : null;

        // Apply changes.
        item.Update(
            name,
            description,
            ingredients,
            price,
            stockQuantity,
            minimumStockQuantity,
            allergens,
            input.IsAvailable
        );

        await uow.Save<IItemRepository>(item);
        await uow.Do();

        logger.LogInformation(
            "Successfully updated Item {ItemId}",
            item.Id
        );

        return item.Id.Value;
    }
}
