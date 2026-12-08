using FrituurApp.Orders.Domain.Orders;
using FrituurApp.Orders.Domain.Orders.ValueObjects;

namespace FrituurApp.Orders.Application.Contracts.Data;

public sealed record OrderData(
    Guid Id,
    IEnumerable<OrderItemData> Items,
    decimal TotalCost,
    CustomerInformationData Customer,
    OrderDetailsData Details,
    string Status
);

public sealed record CustomerInformationData(
    string Name,
    string Email
);

public sealed record OrderDetailsData(
    string Type,
    DateTime RequestedPickupTime,
    string DeliveryAddress
);

public sealed record OrderItemData(
    Guid Id,
    Guid InventoryItemId,
    decimal Price,
    int Quantity,
    decimal LineTotal
);

public static class OrderMapper
{
    public static OrderData ToDto(this Order order)
    {
        return new OrderData(
            order.Id.Value,
            order.Items.Select(item => new OrderItemData(
                item.Id.Value,
                item.InventoryItemId,
                item.Price.Amount,
                item.Quantity,
                item.LineTotal.Amount
            )),
            order.TotalCost.Amount,
            new CustomerInformationData(
                order.Customer.Name,
                order.Customer.Email
            ),
            new OrderDetailsData(
                order.Details.Type.ToString(),
                order.Details.RequestedPickupTime,
                order.Details.DeliveryAddress
            ),
            order.Status.State.ToString()
        );
    }
}