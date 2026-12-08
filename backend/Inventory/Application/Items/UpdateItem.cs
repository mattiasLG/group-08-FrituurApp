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
    IReadOnlyDictionary<string, string>? Name = null,
    IReadOnlyDictionary<string, string>? Description = null,
    IReadOnlyDictionary<string, string>? Ingredients = null,
    decimal? Price = null,
    int? StockQuantity = null,
    int? LowStockThreshold = null,
    bool? IsAvailable = null,
    IReadOnlyList<string>? Allergens = null
);

public sealed class UpdateItem(
    IUnitOfWork uow,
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

        // Update localized text.
        LocalizedText? name = input.Name is not null
            ? LocalizedText.Create(input.Name)
            : null;

        LocalizedText? description = input.Description is not null
            ? LocalizedText.Create(input.Description)
            : null;

        LocalizedText? ingredients = input.Ingredients is not null
            ? LocalizedText.Create(input.Ingredients)
            : null;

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

        return input.Id;
    }
}
