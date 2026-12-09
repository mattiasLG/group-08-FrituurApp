using FrituurApp.Orders.Application.Contracts.Data;
using FrituurApp.Orders.Application.Contracts.Ports;
using FrituurApp.Orders.Domain.Orders;
using FrituurApp.Shared.Application.Contracts.Ports;
using FrituurApp.Shared.Exceptions;
using FrituurApp.Shared.Logging;
using Microsoft.Extensions.Logging;

namespace FrituurApp.Orders.Application.Orders;

public sealed class UpdateOrderStatus(
    IOrdersUnitOfWork uow,
    ILogger<UpdateOrderStatus> logger
) : IUseCase<UpdateOrderStatusInput, OrderStatusData>
{
    public async Task<OrderStatusData> Execute(UpdateOrderStatusInput input, CancellationToken cancellationToken = default)
    {
        Order order = (await uow.Repo<IOrderRepository>().ById(new OrderId(input.OrderId), cancellationToken))
            .OrElseThrow(() => new NotFoundException($"Order '{input.OrderId}' was not found."));

        order.SetOrderStatus(input.NewStatus);

        await uow.Save<IOrderRepository>(order, cancellationToken);
        await uow.Do(cancellationToken);

        logger.LogOrderStatusChanged(order.Id.Value, order.Status.ToString());

        return new OrderStatusData { Id = order.Id.Value, Status = order.Status.ToString() };
    }
}
