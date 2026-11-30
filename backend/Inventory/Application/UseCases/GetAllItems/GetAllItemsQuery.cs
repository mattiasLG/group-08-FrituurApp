namespace FrituurApp.Inventory.Application.UseCases.GetAllItems;

public sealed record GetAllItemsQuery(bool IncludeArchived = false);