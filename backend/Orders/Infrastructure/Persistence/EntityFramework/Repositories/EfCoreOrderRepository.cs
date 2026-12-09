using FrituurApp.Orders.Domain.Entities;
using FrituurApp.Orders.Domain.Repositories;
using FrituurApp.Orders.Infrastructure.Persistence.EntityFramework.Configuration;
using Microsoft.EntityFrameworkCore;

namespace FrituurApp.Orders.Infrastructure.Persistence.EntityFramework.Repositories;

public sealed class EfCoreOrderRepository : IOrderRepository
{
    private readonly OrdersDbContext _context;

    public EfCoreOrderRepository(OrdersDbContext context)
    {
        _context = context;
    }

    public async Task AddAsync(
        Order order,
        CancellationToken cancellationToken = default)
    {
        await _context.Orders.AddAsync(order, cancellationToken);
        await _context.SaveChangesAsync(cancellationToken);
    }

    public async Task<Order?> GetByIdAsync(
        Guid orderId,
        CancellationToken cancellationToken = default)
    {
        return await _context.Orders
            .FirstOrDefaultAsync(
                order => order.Id == orderId,
                cancellationToken);
    }

    public async Task<IReadOnlyList<Order>> GetAllAsync(
        CancellationToken cancellationToken = default)
    {
        return await _context.Orders
            .AsNoTracking()
            .ToListAsync(cancellationToken);
    }

    public async Task UpdateAsync(
        Order order,
        CancellationToken cancellationToken = default)
    {
        var existingOrder = await _context.Orders
            .FirstOrDefaultAsync(
                existing => existing.Id == order.Id,
                cancellationToken);

        if (existingOrder is null)
        {
            throw new InvalidOperationException(
                $"Order with ID {order.Id} was not found.");
        }

        await _context.SaveChangesAsync(cancellationToken);
    }
}