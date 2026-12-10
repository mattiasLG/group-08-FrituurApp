using FrituurApp.Orders.Application.Contracts.Data;
using FrituurApp.Orders.Domain.Orders;
using FrituurApp.Orders.Domain.Orders.ValueObjects;
using FrituurApp.Shared.Application.Contracts.Ports;
using FrituurApp.Shared.Domain.ValueObjects;
using FrituurApp.Shared.Exceptions;
using Microsoft.Extensions.Logging;

namespace FrituurApp.Orders.Application.Orders;

public sealed record UpdateOrderInput(
    Guid Id,
    IEnumerable<UpdateOrderItemInput>? Items = null,
    string? CustomerName = null,
    string? CustomerEmail = null,
    string? OrderType = null,
    DateTime? RequestedPickupTime = null,
    string? DeliveryAddress = null
);

public sealed record UpdateOrderItemInput(
    Guid InventoryItemId,
    decimal Price,
    int Quantity
);

public sealed class UpdateOrder(
    IOrdersUnitOfWork uow,
    ILogger<UpdateOrder> logger
) : IUseCase<UpdateOrderInput, Guid>
{
    public async Task<Guid> Execute(UpdateOrderInput input)
    {
        logger.LogInformation("Updating Order");

        IOrderRepository repo = uow.Repo<IOrderRepository>();

        OrderId orderId = new(input.Id);

        Order order = (await repo.ById(orderId))
            .OrElseThrow(() => new NotFoundException(
                $"Order with ID {input.Id} not found."
            ));

        // Update customer information.
        CustomerInformation? customer =
            input.CustomerName is not null || input.CustomerEmail is not null
                ? CustomerInformation.Create(
                    input.CustomerName ?? order.Customer.Name,
                    input.CustomerEmail ?? order.Customer.Email
                )
                : null;

        // Update order details.
        OrderDetails? details =
            input.OrderType is not null ||
            input.RequestedPickupTime.HasValue ||
            input.DeliveryAddress is not null
                ? OrderDetails.Create(
                    input.OrderType ?? order.Details.Type.ToString(),
                    input.RequestedPickupTime ?? order.Details.RequestedPickupTime,
                    input.DeliveryAddress ?? order.Details.DeliveryAddress
                )
                : null;

        // Update order items.
        List<OrderItem>? items = input.Items is not null
            ? [.. input.Items.Select(item => OrderItem.Create(
                item.InventoryItemId,
                Price.Create(item.Price),
                item.Quantity
            ))]
            : null;

        // Apply changes.
        order.Update(
            items,
            customer,
            details
        );

        await uow.Save<IOrderRepository>(order);
        await uow.Do();

        logger.LogInformation(
            "Successfully updated Order {OrderId}",
            order.Id.Value
        );

        return input.Id;
    }
}