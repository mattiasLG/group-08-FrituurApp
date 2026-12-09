using Aornis;
using FrituurApp.Orders.Application.Contracts.Data;
using FrituurApp.Orders.Application.Contracts.Ports;
using FrituurApp.Orders.Infrastructure.Persistence.EntityFramework.Configuration;
using Microsoft.EntityFrameworkCore;

namespace FrituurApp.Orders.Infrastructure.Persistence.EntityFramework.Queries;

public sealed class OrderStatusByIdQuery(
    OrdersQueryDbContext context
) : IOrderStatusByIdQuery
{
    public async Task<Optional<OrderStatusData>> Fetch(Guid orderId, CancellationToken cancellationToken = default)
    {
        OrderStatusData? status = await context.Orders
            .Where(order => order.Id == orderId)
            .Select(order => new OrderStatusData { Id = order.Id, Status = order.Status })
            .SingleOrDefaultAsync(cancellationToken);

        return Optional.Of(status);
    }
}
