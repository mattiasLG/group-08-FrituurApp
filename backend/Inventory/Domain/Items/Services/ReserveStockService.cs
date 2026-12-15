using FrituurApp.Inventory.Domain.Items.DomainExceptions;

namespace FrituurApp.Inventory.Domain.Items.Services;

public static class ReserveStockService
{
    public static IReadOnlyList<Item> Reserve(IReadOnlyList<(Item, int)> values)
    {
        
        foreach ((Item item, int amount) in values)
        {
            if (!item.CheckIfEnoughStock(amount))
            {
                throw new InsufficientStockToReserve();
            }
        }

        IList<Item> result = [];

        foreach((Item item, int amount) in values)
        {
            item.ReserveStock(amount);
            result.Add(item);
        }

        return result.ToList().AsReadOnly();
    }
}