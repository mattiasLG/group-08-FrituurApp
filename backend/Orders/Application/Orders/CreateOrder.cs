using FrituurApp.Orders.Application.Contracts.Data;
using FrituurApp.Orders.Domain.Orders;
using FrituurApp.Orders.Domain.Orders.ValueObjects;
using FrituurApp.Shared.Application.Contracts.Ports;
using FrituurApp.Shared.Domain.ValueObjects;
using Microsoft.Extensions.Logging;

namespace FrituurApp.Orders.Application.Orders;

public sealed record CreateOrderInput(
    IEnumerable<CreateOrderItemInput> Items,
    string CustomerName,
    string CustomerEmail,
    string OrderType,
    DateTime RequestedPickupTime,
    string DeliveryAddress
);

public sealed record CreateOrderItemInput(
    Guid InventoryItemId,
    decimal Price,
    int Quantity
);

public sealed class CreateOrder(
    IOrdersUnitOfWork uow,
    ILogger<CreateOrder> logger
) : IUseCase<CreateOrderInput, Guid>
{
    public async Task<Guid> Execute(CreateOrderInput input)
    {
        logger.LogInformation("Creating new Order");

        CustomerInformation customer = CustomerInformation.Create(
            input.CustomerName,
            input.CustomerEmail
        );

        OrderDetails details = OrderDetails.Create(
            input.OrderType,
            input.RequestedPickupTime,
            input.DeliveryAddress
        );

        List<OrderItem> orderItems = [];

        foreach (CreateOrderItemInput item in input.Items)
        {
            OrderItem orderItem = OrderItem.Create(
                item.InventoryItemId,
                Price.Create(item.Price),
                item.Quantity
            );

            orderItems.Add(orderItem);
        }

        Order order = Order.Create(
            orderItems,
            customer,
            details
        );

        await uow.Save<IOrderRepository>(order);
        await uow.Do();

        logger.LogInformation(
            "Order created successfully with ID {OrderId}",
            order.Id.Value
        );

        return order.Id.Value;
    }
}