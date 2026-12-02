using FrituurApp.Inventory.Domain.Enums;
using FrituurApp.Inventory.Domain.Items.DomainExceptions;
using FrituurApp.Inventory.Domain.Items.ValueObjects;
using FrituurApp.Shared.Domain;

namespace FrituurApp.Inventory.Domain.Items;

public readonly record struct ItemId(Guid Value) : IEntityId;

public sealed class Item : AggregateRoot<ItemId>
{
    public ItemInformation ItemInformation { get; private set; }
    public Price Price { get; private set; }
    public StockQuantity StockQuantity { get; private set; }
    public MinimumStockQuantity MinimumStockQuantity { get; private set; }
    public List<Allergen> Allergens { get; private set; }
    public bool IsAvailable { get; private set; }

    public static Item Create(
        ItemInformation itemInformation,
        Price price,
        StockQuantity stockQuantity,
        MinimumStockQuantity minimumStockQuantity,
        List<Allergen> allergens,
        bool isAvailable,
        ItemId? id = null
    )
    {
        Item item = new Item(
            id ?? EntityId.New<ItemId>(),
            itemInformation,
            price,
            stockQuantity,
            minimumStockQuantity,
            allergens,
            isAvailable
        );

        item.ValidateState();

        return item;
    }

    private Item(
        ItemId id,
        ItemInformation itemInformation,
        Price price,
        StockQuantity stockQuantity,
        MinimumStockQuantity minimumStockQuantity,
        List<Allergen> allergens,
        bool isAvailable
        ) : base(id)
    {
        ItemInformation = itemInformation;
        Price = price;
        StockQuantity = stockQuantity;
        MinimumStockQuantity = minimumStockQuantity;
        Allergens = allergens;
        IsAvailable = isAvailable;
    }

#pragma warning disable CS8618 // Non-nullable field must contain a non-null value when exiting constructor. Consider adding the 'required' modifier or declaring as nullable.
    private Item() : base(default!) { }
#pragma warning restore CS8618 // Non-nullable field must contain a non-null value when exiting constructor. Consider adding the 'required' modifier or declaring as nullable.


    public void Update(
        ItemInformation? itemInformation = null,
        Price? price = null,
        StockQuantity? stockQuantity = null,
        MinimumStockQuantity? minimumStockQuantity = null,
        List<Allergen>? allergens = null,
        bool? isAvailable = null
        )
    {
        ItemInformation = itemInformation ?? ItemInformation;
        Price = price ?? Price;
        StockQuantity = stockQuantity ?? StockQuantity;
        MinimumStockQuantity = minimumStockQuantity ?? MinimumStockQuantity;
        Allergens = allergens ?? Allergens;
        IsAvailable = isAvailable ?? IsAvailable;

        ValidateState();
    }

    public void IncreaseStock(int amount)
    {
        StockQuantity = StockQuantity.Increase(amount);

        ValidateState();
    }

    public void DecreaseStock(int amount)
    {
        StockQuantity = StockQuantity.Decrease(amount);

        ValidateState();
    }

    public override void ValidateState()
    {
        BaseDomainAsserts.EnsureListNotEmpty<EmptyItemAllergensList, Allergen>(Allergens);
        Asserts.EnsureNotEmpty(ItemInformation);
        Asserts.EnsureNotEmpty(Price);
        Asserts.EnsureNotEmpty(StockQuantity);
        Asserts.EnsureNotEmpty(MinimumStockQuantity);
        
    }
}