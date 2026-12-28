using FrituurApp.Orders.Application.Contracts.Data;
using FrituurApp.Orders.Domain.Orders;
using FrituurApp.Orders.Domain.Orders.ValueObjects;
using FrituurApp.Shared.Application.Contracts.Ports;
using FrituurApp.Shared.Exceptions;
using Microsoft.Extensions.Logging;

namespace FrituurApp.Orders.Application.Orders;

public sealed record HandleOrderReservationResultInput(
    Guid OrderId,
    bool IsSucceeded
);

public sealed class HandleOrderReservationResult(
    IOrdersUnitOfWork uow,
    ILogger<HandleOrderReservationResult> logger
) : IUseCase<HandleOrderReservationResultInput>
{
    public async Task Execute(HandleOrderReservationResultInput input)
    {
        logger.LogInformation(
            "Handling reservation result for Order {OrderId}",
            input.OrderId
        );

        IOrderRepository repo = uow.Repo<IOrderRepository>();

        OrderId orderId = new(input.OrderId);

        Order order = (await repo.ById(orderId))
            .OrElseThrow(() => new NotFoundException(
                $"Order with ID {input.OrderId} not found."
            ));

        OrderStatus newStatus = input.IsSucceeded
            ? OrderStatus.PendingPayment()
            : OrderStatus.Cancelled();

        order.TransitionOrderStatus(newStatus);

        await uow.Save<IOrderRepository>(order);
        await uow.Do();

        logger.LogInformation(
            "Successfully handled reservation result for Order {OrderId}",
            input.OrderId
        );
    }
}