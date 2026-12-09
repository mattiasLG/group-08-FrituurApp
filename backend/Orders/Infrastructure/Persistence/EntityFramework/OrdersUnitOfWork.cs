using FrituurApp.Orders.Application.Ports;
using FrituurApp.Orders.Domain.Entities;
using FrituurApp.Orders.Domain.Repositories;
using FrituurApp.Orders.Infrastructure.Persistence.EntityFramework.Configuration;

namespace FrituurApp.Orders.Infrastructure.Persistence.EntityFramework;

public sealed class OrdersUnitOfWork(OrdersDbContext context, IOrderRepository repository)
    : IOrdersUnitOfWork
{
    public Task<Order?> GetOrderAsync(Guid id, CancellationToken cancellationToken = default) =>
        repository.GetByIdAsync(id, cancellationToken);

    public Task<IReadOnlyList<Order>> GetOrdersAsync(CancellationToken cancellationToken = default) =>
        repository.GetAllAsync(cancellationToken);

    public Task AddOrderAsync(Order order, CancellationToken cancellationToken = default) =>
        repository.AddAsync(order, cancellationToken);

    public async Task SaveChangesAsync(CancellationToken cancellationToken = default) =>
        await context.SaveChangesAsync(cancellationToken);
}
