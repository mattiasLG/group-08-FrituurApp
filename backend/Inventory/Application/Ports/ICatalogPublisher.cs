using FrituurApp.Inventory.Shared.IntegrationEvents;

namespace FrituurApp.Inventory.Application.Ports;

/// <summary>
/// Port to tell the customer catalog (Orders module) about changes.
/// Implemented in Infrastructure (in-process event bus, or direct call to the Orders application service).
/// </summary>
public interface ICatalogPublisher
{
    Task PublishItemAddedAsync(ItemAddedIntegrationEvent integrationEvent, CancellationToken cancellationToken = default);

    Task PublishItemUpdatedAsync(ItemUpdatedIntegrationEvent integrationEvent, CancellationToken cancellationToken = default);

    Task PublishItemRemovedAsync(ItemRemovedIntegrationEvent integrationEvent, CancellationToken cancellationToken = default);
}