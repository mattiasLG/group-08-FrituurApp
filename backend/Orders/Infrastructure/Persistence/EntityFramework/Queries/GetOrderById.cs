using FrituurApp.Orders.Application.Contracts.Data;
using FrituurApp.Orders.Application.Contracts.Ports;
using FrituurApp.Orders.Infrastructure.Persistence.EntityFramework.Configuration;
using Microsoft.EntityFrameworkCore;

namespace FrituurApp.Orders.Infrastructure.Persistence.EntityFramework.Queries;

public sealed class GetOrderByIdQuery(
    OrderQueryDbContext context
) : IGetOrderById
{
    public async Task<OrderData> Fetch(Guid orderId)
    {
        return await context.Item
                .AsNoTracking()
                .Where(x => x.Id == orderId)
                .FirstAsync();
    }
}