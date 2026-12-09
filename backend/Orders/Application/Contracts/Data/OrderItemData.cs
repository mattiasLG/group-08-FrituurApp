namespace FrituurApp.Orders.Application.Contracts.Data;

public sealed record OrderItemData
{
    public Guid InventoryItemId { get; init; }
    public Dictionary<string, string> Name { get; init; } = [];
    public Dictionary<string, string> Description { get; init; } = [];
    public Dictionary<string, string> Ingredients { get; init; } = [];
    public decimal UnitPrice { get; init; }
    public int Quantity { get; init; }
    public int StockQuantity { get; init; }
    public bool IsCatalogAvailable { get; init; }
    public List<string> Allergens { get; init; } = [];

    public decimal LineTotal => UnitPrice * Quantity;
    public bool IsAvailable => IsCatalogAvailable && StockQuantity >= Quantity;
}
