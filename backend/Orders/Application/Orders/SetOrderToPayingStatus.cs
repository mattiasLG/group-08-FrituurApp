using FrituurApp.Orders.Application.Contracts.Data;
using FrituurApp.Orders.Domain.Orders;
using FrituurApp.Orders.Domain.Orders.ValueObjects;
using FrituurApp.Shared.Application.Contracts.Ports;
using FrituurApp.Shared.Exceptions;
using Microsoft.Extensions.Logging;

namespace FrituurApp.Orders.Application.Orders;

public sealed record SetOrderToPayingStatusInput(
    Guid Id
);

public sealed class SetOrderToPayingStatus(
    IOrdersUnitOfWork uow,
    ILogger<SetOrderToPayingStatus> logger
) : IUseCase<SetOrderToPayingStatusInput>
{
    public async Task Execute(SetOrderToPayingStatusInput input)
    {
        logger.LogInformation(
            "Updating status of Order {OrderId}",
            input.Id
        );

        IOrderRepository repo = uow.Repo<IOrderRepository>();

        OrderId orderId = new(input.Id);

        Order order = (await repo.ById(orderId))
            .OrElseThrow(() => new NotFoundException(
                $"Order with ID {input.Id} not found."
            ));

        order.TransitionOrderStatus(OrderStatus.Paying());

        await uow.Save<IOrderRepository>(order);
        await uow.Do();

        logger.LogInformation(
            "Successfully updated status of Order {OrderId}",
            input.Id
        );
    }
}