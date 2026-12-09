using FrituurApp.Orders.Domain.Entities;
using FrituurApp.Shared.Application.Contracts.Ports;

namespace FrituurApp.Orders.Application.Ports;

public interface IOrdersUnitOfWork : IUnitOfWork
{
    Task<Order?> GetOrderAsync(Guid id, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<Order>> GetOrdersAsync(CancellationToken cancellationToken = default);
    Task AddOrderAsync(Order order, CancellationToken cancellationToken = default);
}
