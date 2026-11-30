using FrituurApp.Inventory.Application.Common;
using FrituurApp.Inventory.Application.DTOs;
using FrituurApp.Inventory.Application.Ports;
using FrituurApp.Inventory.Domain.Entities;
using FrituurApp.Inventory.Domain.Repositories;
using FrituurApp.Inventory.Domain.ValueObjects;
using FrituurApp.Inventory.Shared.IntegrationEvents;

namespace FrituurApp.Inventory.Application.UseCases.AddItem;

public sealed class AddItemUseCase(IItemRepository repository, ICatalogPublisher catalogPublisher)
{
    public async Task<ItemDto> HandleAsync(AddItemCommand command, CancellationToken cancellationToken = default)
    {
        var item = Item.Create(
            LocalizedTextMapper.ToLocalizedText(command.Name),
            LocalizedTextMapper.ToLocalizedText(command.Description),
            LocalizedTextMapper.ToLocalizedText(command.Ingredients),
            Money.Create(command.Price),
            command.StockQuantity,
            command.Allergens,
            command.LowStockThreshold ?? Item.DefaultLowStockThreshold);

        await repository.AddAsync(item, cancellationToken);
        item.ClearDomainEvents();

        await catalogPublisher.PublishItemAddedAsync(
            new ItemAddedIntegrationEvent(item.ToSnapshot()), cancellationToken);

        return item.ToDto();
    }
}