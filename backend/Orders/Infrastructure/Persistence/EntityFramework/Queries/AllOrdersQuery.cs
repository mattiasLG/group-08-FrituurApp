using FrituurApp.Orders.Application.Contracts.Data;
using FrituurApp.Orders.Application.Contracts.Ports;
using FrituurApp.Orders.Infrastructure.Persistence.EntityFramework.Configuration;
using Microsoft.EntityFrameworkCore;

namespace FrituurApp.Orders.Infrastructure.Persistence.EntityFramework.Queries;

public sealed class AllOrdersQuery(
    OrdersQueryDbContext context
) : IAllOrdersQuery
{
    public async Task<IReadOnlyList<OrderData>> Fetch(CancellationToken cancellationToken = default)
    {
        return await context.Orders.ToListAsync(cancellationToken);
    }
}
