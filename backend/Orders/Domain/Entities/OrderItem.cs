using FrituurApp.Orders.Domain.Enums;
using FrituurApp.Orders.Domain.ValueObjects;

namespace FrituurApp.Orders.Domain.Entities;

public sealed class OrderItem
{
    public Guid InventoryItemId { get; private set; }

    public LocalizedText Name { get; private set; }

    public LocalizedText Description { get; private set; }

    public LocalizedText Ingredients { get; private set; }

    public Money Price { get; private set; }

    public int StockQuantity { get; private set; }

    public int Quantity { get; private set; }

    private readonly HashSet<Allergen> _allergens = new();
    public IReadOnlySet<Allergen> Allergens => _allergens;

    // Availability captured when the item is added to the order.
    public bool IsCatalogAvailable { get; private set; }

    public bool IsAvailable => CheckAvailability();

    public Money LineTotal => Money.Create(Price.Amount * Quantity);

    private OrderItem()
    {
        Name = null!;
        Description = null!;
        Ingredients = null!;
        Price = null!;
    }

    private OrderItem(
        Guid inventoryItemId,
        LocalizedText name,
        LocalizedText description,
        LocalizedText ingredients,
        Money price,
        int stockQuantity,
        int quantity,
        IEnumerable<Allergen> allergens,
        bool isCatalogAvailable)
    {
        InventoryItemId = inventoryItemId;
        Name = name;
        Description = description;
        Ingredients = ingredients;
        Price = price;
        StockQuantity = stockQuantity;
        Quantity = quantity;
        IsCatalogAvailable = isCatalogAvailable;

        _allergens = new HashSet<Allergen>(allergens);
    }

    public static OrderItem Create(
        Guid inventoryItemId,
        LocalizedText name,
        LocalizedText description,
        LocalizedText ingredients,
        Money price,
        int stockQuantity,
        int quantity,
        IEnumerable<Allergen> allergens,
        bool isCatalogAvailable)
    {
        if (inventoryItemId == Guid.Empty)
            throw new ArgumentException("Inventory item ID is required.");

        ArgumentNullException.ThrowIfNull(name);
        ArgumentNullException.ThrowIfNull(description);
        ArgumentNullException.ThrowIfNull(ingredients);
        ArgumentNullException.ThrowIfNull(price);
        ArgumentNullException.ThrowIfNull(allergens);

        if (stockQuantity < 0)
            throw new ArgumentException("Stock cannot be negative.");

        if (quantity <= 0)
            throw new ArgumentException("Quantity must be greater than zero.");

        var item = new OrderItem(
            inventoryItemId,
            name,
            description,
            ingredients,
            price,
            stockQuantity,
            quantity,
            allergens,
            isCatalogAvailable);

        return item;
    }

    public bool CheckAvailability()
    {
        return IsCatalogAvailable && StockQuantity >= Quantity;
    }
}