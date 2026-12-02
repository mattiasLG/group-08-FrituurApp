using FrituurApp.Inventory.Application.Contracts.Ports;
using FrituurApp.Inventory.Domain.Enums;
using FrituurApp.Inventory.Domain.Items;
using FrituurApp.Inventory.Domain.Items.ValueObjects;
using FrituurApp.Shared.Application.Contracts.Ports;
using Howestprime.Movies.Shared.Exceptions;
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
    ILogger logger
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


        ItemInformation? itemInformation = null;

        if (input.Name is not null ||
            input.Description is not null ||
            input.Ingredients is not null)
        {
            itemInformation = ItemInformation.Create(
                input.Name is not null
                    ? LocalizedText.Create(input.Name)
                    : item.ItemInformation.Name,

                input.Description is not null
                    ? LocalizedText.Create(input.Description)
                    : item.ItemInformation.Description,

                input.Ingredients is not null
                    ? LocalizedText.Create(input.Ingredients)
                    : item.ItemInformation.Ingrediants
            );
        }

        Price? price = input.Price.HasValue
            ? Price.Create(input.Price.Value)
            : null;


        StockQuantity? stockQuantity = null;

        if (input.StockQuantity.HasValue)
        {
            stockQuantity = StockQuantity.Create(
                input.StockQuantity ?? item.StockQuantity.Amount
            );
        }

        MinimumStockQuantity? minimumStockQuantity = null;
        if (input.LowStockThreshold.HasValue)
        {
            minimumStockQuantity = MinimumStockQuantity.Create(
                input.LowStockThreshold ?? item.MinimumStockQuantity.Amount);
        }


        // Update allergens.
        List<Allergen>? allergens = input.Allergens is not null
            ? [.. input.Allergens.Select(a=> Allergen.Create(a))]
            : null;

        // Apply changes.
        item.Update(
            itemInformation,
            price,
            stockQuantity,
            minimumStockQuantity,
            allergens,
            input.IsAvailable
        );

        await uow.Save<IItemRepository>(item);
        await uow.Do();

        logger.LogInformation("Successfully updated Item {ItemId}", item.Id);

        return input.Id;
    }
}