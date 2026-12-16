using FrituurApp.Orders.Application.Contracts.Data;
using FrituurApp.Orders.Application.Contracts.Ports;
using FrituurApp.Orders.Infrastructure.Persistence.EntityFramework.Configuration;
using Microsoft.EntityFrameworkCore;

namespace FrituurApp.Orders.Infrastructure.Persistence.EntityFramework.Queries;

public sealed class GetAllOrdersQuery(
    OrderQueryDbContext context
) : IGetAllOrders
{
    public async Task<IReadOnlyList<OrderData>> Fetch()
    {
        return await context.Item
                .AsNoTracking()
                .ToListAsync();
    }
}