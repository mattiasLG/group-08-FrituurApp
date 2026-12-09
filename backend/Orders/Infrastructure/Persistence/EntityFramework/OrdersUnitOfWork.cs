using FrituurApp.Orders.Application.Contracts.Ports;
using FrituurApp.Orders.Domain.Orders;
using FrituurApp.Orders.Infrastructure.Persistence.EntityFramework.Configuration;
using FrituurApp.Shared.Infrastructure.Persistence.EntityFramework.Repositories;

namespace FrituurApp.Orders.Infrastructure.Persistence.EntityFramework;

public sealed class OrdersUnitOfWork : EfCoreUnitOfWork<OrdersDbContext>, IOrdersUnitOfWork
{
    public OrdersUnitOfWork(OrdersDbContext context, IOrderRepository orderRepository) : base(context)
    {
        Register(orderRepository);
    }
}
