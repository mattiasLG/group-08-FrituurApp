using FrituurApp.Shared.Application.Contracts.Ports;
using FrituurApp.Orders.Domain.Entities;
using FrituurApp.Orders.Domain.Repositories;
using FrituurApp.Shared.Exceptions;
using FrituurApp.Orders.Application.DTOs;
using FrituurApp.Orders.Application.Ports;

namespace FrituurApp.Orders.Application.UseCases.UpdateOrderStatus;

public sealed class UpdateOrderStatusUseCase(
    IOrdersUnitOfWork unitOfWork) : IUseCase<UpdateOrderStatusCommand, OrderStatusDto>
{
    public async Task<OrderStatusDto> Execute(
        UpdateOrderStatusCommand command,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(command);

        var order = (await unitOfWork.Repo<IOrderRepository>().ById(new OrderId(command.OrderId), cancellationToken))
            .OrElseThrow(() => new NotFoundException($"Order '{command.OrderId}' was not found."));

        order.SetOrderStatus(command.NewStatus);

        await unitOfWork.Save<IOrderRepository>(order, cancellationToken);
        await unitOfWork.Do(cancellationToken);

        return new OrderStatusDto(order.Id.Value, order.Status);
    }
}
