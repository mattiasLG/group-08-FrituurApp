using FrituurApp.Inventory.Domain.Items.DomainExceptions;
using FrituurApp.Inventory.Domain.Items.ValueObjects;
using FrituurApp.Shared.Domain;
using FrituurApp.Shared.Domain.ValueObjects;

namespace FrituurApp.Inventory.Domain.Items;

public readonly record struct ItemId(Guid Value) : IEntityId;

public sealed class Item : AggregateRoot<ItemId>
{
    public LocalizedText Name { get; private set; }
    public LocalizedText Description { get; private set; }
    public LocalizedText Ingredients { get; private set; }
    public Price Price { get; private set; }
    public StockQuantity StockQuantity { get; private set; }
    public StockQuantity ReservedStockQuantity { get; private set; }
    public MinimumStockQuantity MinimumStockQuantity { get; private set; }
    public List<Allergen> Allergens { get; private set; }
    public bool IsAvailable { get; private set; }

    public static Item Create(
        LocalizedText name,
        LocalizedText description,
        LocalizedText Ingredients,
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
            name,
            description,
            Ingredients,
            price,
            stockQuantity,
            StockQuantity.Create(0),
            minimumStockQuantity,
            allergens,
            isAvailable
        );

        item.ValidateState();

        return item;
    }

    private Item(
        ItemId id,
        LocalizedText name,
        LocalizedText description,
        LocalizedText ingredients,
        Price price,
        StockQuantity stockQuantity,
        StockQuantity reservedStockQuantity,
        MinimumStockQuantity minimumStockQuantity,
        List<Allergen> allergens,
        bool isAvailable
        ) : base(id)
    {
        Name = name;
        Description = description;
        Ingredients = ingredients;
        Price = price;
        StockQuantity = stockQuantity;
        ReservedStockQuantity = reservedStockQuantity;
        MinimumStockQuantity = minimumStockQuantity;
        Allergens = allergens;
        IsAvailable = isAvailable;
    }

#pragma warning disable CS8618 // Non-nullable field must contain a non-null value when exiting constructor. Consider adding the 'required' modifier or declaring as nullable.
    private Item() : base(default!) { }
#pragma warning restore CS8618 // Non-nullable field must contain a non-null value when exiting constructor. Consider adding the 'required' modifier or declaring as nullable.


    public void Update(
        LocalizedText? name = null,
        LocalizedText? description = null,
        LocalizedText? ingredients = null,
        Price? price = null,
        StockQuantity? stockQuantity = null,
        MinimumStockQuantity? minimumStockQuantity = null,
        List<Allergen>? allergens = null,
        bool? isAvailable = null
        )
    {
        Name = name ?? Name;
        Description = description ?? Description;
        Ingredients = ingredients ?? Ingredients;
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

    public void ReserveStock(int amount)
    {
        ItemAsserts.EnsureReservingStockDoesNotGoNegetive(StockQuantity, ReservedStockQuantity, amount);
        ReservedStockQuantity = ReservedStockQuantity.Increase(amount);

        ValidateState();
    }

    public void RemoveStock(int amount)
    {
        ReservedStockQuantity = ReservedStockQuantity.Decrease(amount);

        ValidateState();
    }

    public bool CheckIfEnoughStock(int amount)
    {
        return StockQuantity.Amount-ReservedStockQuantity.Amount-amount>=0;
    }

    public override void ValidateState()
    {
        BaseDomainAsserts.EnsureListNotEmpty<EmptyItemAllergensList, Allergen>(Allergens);
        Asserts.EnsureNotEmpty(Name);
        Asserts.EnsureNotEmpty(Description);
        Asserts.EnsureNotEmpty(Ingredients);
        Asserts.EnsureNotEmpty(Price);
        Asserts.EnsureNotEmpty(StockQuantity);
        Asserts.EnsureNotEmpty(ReservedStockQuantity);
        Asserts.EnsureNotEmpty(MinimumStockQuantity);

    }
}