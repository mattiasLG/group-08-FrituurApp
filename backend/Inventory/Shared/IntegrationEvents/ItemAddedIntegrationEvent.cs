namespace FrituurApp.Inventory.Shared.IntegrationEvents;

public sealed record ItemAddedIntegrationEvent(CatalogItemSnapshot Item);