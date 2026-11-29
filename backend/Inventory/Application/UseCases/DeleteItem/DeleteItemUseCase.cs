using FrituurApp.Inventory.Application.Exceptions;
using FrituurApp.Inventory.Application.Ports;
using FrituurApp.Inventory.Domain.Repositories;
using FrituurApp.Inventory.Shared.IntegrationEvents;

namespace FrituurApp.Inventory.Application.UseCases.DeleteItem;

/// <summary>Soft delete: the item is archived so historical orders stay intact.</summary>
public sealed class DeleteItemUseCase(IItemRepository repository, ICatalogPublisher catalogPublisher)
{
    public async Task HandleAsync(DeleteItemCommand command, CancellationToken cancellationToken = default)
    {
        var item = await repository.GetByIdAsync(command.Id, cancellationToken)
            ?? throw new ItemNotFoundException(command.Id);

        item.Archive();

        await repository.UpdateAsync(item, cancellationToken);
        item.ClearDomainEvents();

        await catalogPublisher.PublishItemRemovedAsync(
            new ItemRemovedIntegrationEvent(item.Id), cancellationToken);
    }
}