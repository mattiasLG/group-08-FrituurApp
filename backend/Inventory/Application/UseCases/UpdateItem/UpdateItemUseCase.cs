using FrituurApp.Inventory.Application.Common;
using FrituurApp.Inventory.Application.DTOs;
using FrituurApp.Inventory.Application.Exceptions;
using FrituurApp.Inventory.Application.Ports;
using FrituurApp.Inventory.Domain.Repositories;
using FrituurApp.Inventory.Domain.ValueObjects;
using FrituurApp.Inventory.Shared.IntegrationEvents;

namespace FrituurApp.Inventory.Application.UseCases.UpdateItem;

public sealed class UpdateItemUseCase(IItemRepository repository, ICatalogPublisher catalogPublisher)
{
    public async Task<ItemDto> HandleAsync(UpdateItemCommand command, CancellationToken cancellationToken = default)
    {
        var item = await repository.GetByIdAsync(command.Id, cancellationToken)
            ?? throw new ItemNotFoundException(command.Id);

        item.Update(
            LocalizedTextMapper.ToLocalizedText(command.Name),
            LocalizedTextMapper.ToLocalizedText(command.Description),
            LocalizedTextMapper.ToLocalizedText(command.Ingredients),
            Money.Create(command.Price),
            command.Allergens);

        if (command.LowStockThreshold.HasValue)
            item.ChangeLowStockThreshold(command.LowStockThreshold.Value);

        item.SetStock(command.StockQuantity);
        item.SetAvailability(command.IsAvailable);

        await repository.UpdateAsync(item, cancellationToken);
        item.ClearDomainEvents();

        await catalogPublisher.PublishItemUpdatedAsync(
            new ItemUpdatedIntegrationEvent(item.ToSnapshot()), cancellationToken);

        return item.ToDto();
    }
}