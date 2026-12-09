using FrituurApp.Orders.Application.DTOs;
using FrituurApp.Orders.Application.Ports;
using FrituurApp.Orders.Domain.Entities;
using FrituurApp.Orders.Infrastructure.Persistence.EntityFramework.Configuration;
using Microsoft.EntityFrameworkCore;
namespace FrituurApp.Orders.Infrastructure.Persistence.EntityFramework.Repositories;

public sealed class OrderQueries(OrdersDbContext context) : IOrdersQuery, IOrderDetailsQuery, IOrderStatusQuery
{
    public async Task<IReadOnlyList<OrderDetailsDto>> Fetch(CancellationToken cancellationToken = default) =>
        (await context.Orders.AsNoTracking().ToListAsync(cancellationToken)).Select(OrderDetailsMapper.Map).ToList();
    async Task<OrderDetailsDto?> IOrderDetailsQuery.Fetch(Guid id, CancellationToken cancellationToken)
    {
        Order? order = await context.Orders.AsNoTracking().SingleOrDefaultAsync(order => order.Id == new OrderId(id), cancellationToken);
        return order is null ? null : OrderDetailsMapper.Map(order);
    }
    Task<OrderStatusDto?> IOrderStatusQuery.Fetch(Guid id, CancellationToken cancellationToken) =>
        context.Orders.AsNoTracking().Where(order => order.Id == new OrderId(id))
            .Select(order => new OrderStatusDto(id, order.Status)).SingleOrDefaultAsync(cancellationToken);
}
