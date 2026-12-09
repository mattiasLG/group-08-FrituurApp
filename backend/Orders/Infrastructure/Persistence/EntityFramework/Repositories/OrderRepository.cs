using FrituurApp.Orders.Domain.Orders;
using FrituurApp.Orders.Infrastructure.Persistence.EntityFramework.Configuration;
using FrituurApp.Shared.Infrastructure.Persistence.EntityFramework.Repositories;

namespace FrituurApp.Orders.Infrastructure.Persistence.EntityFramework.Repositories;

public sealed class OrderRepository(OrderDomainDbContext context): EfCoreGenericRepository<Order, OrderId, OrderDomainDbContext>(context), IOrderRepository
{
    
}