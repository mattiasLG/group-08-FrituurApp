using FrituurApp.Orders.Application.Contracts.Data;
using FrituurApp.Orders.Domain.Orders;
using FrituurApp.Shared.Application.Contracts.Ports;
using FrituurApp.Shared.Exceptions;
using Microsoft.Extensions.Logging;

namespace FrituurApp.Orders.Application.Orders;

public sealed record DeleteOrderInput(
    Guid Id
);

public sealed class DeleteOrder(
    IOrdersUnitOfWork uow,
    ILogger<DeleteOrder> logger
) : IUseCase<DeleteOrderInput>
{
    async Task IUseCase<DeleteOrderInput>.Execute(DeleteOrderInput input)
    {
        logger.LogInformation(
            "Removing Order with ID: {OrderId}",
            input.Id
        );

        IOrderRepository repo = uow.Repo<IOrderRepository>();

        OrderId orderId = new(input.Id);

        Order order = (await repo.ById(orderId))
            .OrElseThrow(() => new NotFoundException(
                $"Order with ID {input.Id} not found."
            ));

        await repo.Remove(order);
        await uow.Do();

        logger.LogInformation(
            "Successfully removed Order {OrderId}",
            input.Id
        );
    }
}