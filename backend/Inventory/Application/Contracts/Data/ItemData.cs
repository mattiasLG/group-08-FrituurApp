namespace FrituurApp.Inventory.Application.Contracts.Data;

public sealed record ItemData
{
    public Guid Id { get; init; }
    public Dictionary<string, string> Name { get; init; } = [];
    public Dictionary<string, string> Description { get; init; } = [];
    public Dictionary<string, string> Ingredients { get; init; } = [];
    public decimal Price { get; init; }
    public int StockQuantity { get; init; }
    public int ReservedStockQuantity { get; init; }
    public int MinimumStockQuantity { get; init; }
    public List<string> Allergens { get; init; } = [];
    public bool IsAvailable { get; init; }
}