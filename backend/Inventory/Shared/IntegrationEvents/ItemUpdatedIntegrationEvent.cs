namespace FrituurApp.Inventory.Shared.IntegrationEvents;

public sealed record ItemUpdatedIntegrationEvent(CatalogItemSnapshot Item);