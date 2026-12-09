using Aornis;
using FrituurApp.Orders.Application.Contracts.Data;
using FrituurApp.Orders.Application.Contracts.Ports;
using FrituurApp.Orders.Infrastructure.Persistence.EntityFramework.Configuration;
using Microsoft.EntityFrameworkCore;

namespace FrituurApp.Orders.Infrastructure.Persistence.EntityFramework.Queries;

public sealed class OrderByIdQuery(
    OrdersQueryDbContext context
) : IOrderByIdQuery
{
    public async Task<Optional<OrderData>> Fetch(Guid orderId, CancellationToken cancellationToken = default)
    {
        OrderData? order = await context.Orders
            .SingleOrDefaultAsync(order => order.Id == orderId, cancellationToken);

        return Optional.Of(order);
    }
}
