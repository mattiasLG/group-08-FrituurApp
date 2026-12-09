using FrituurApp.Orders.Domain.Entities;

namespace FrituurApp.Orders.Application.DTOs;

public static class OrderDetailsMapper
{
    public static OrderDetailsDto Map(Order order)
    {
        var items = order.Items.Select(item =>
            new OrderItemDetailsDto(
                item.InventoryItemId,
                item.Name.Values,
                item.Description.Values,
                item.Ingredients.Values,
                item.Price.Amount,
                item.Quantity,
                item.StockQuantity,
                item.LineTotal.Amount,
                item.Allergens.ToList(),
                item.IsAvailable))
            .ToList();

        return new OrderDetailsDto(
            order.Id.Value,
            items,
            order.TotalCost.Amount,
            order.Customer.Name,
            order.Customer.Email,
            order.Details.Type,
            order.Details.RequestedPickupTime,
            order.Details.DeliveryAddress,
            order.Status);
    }
}