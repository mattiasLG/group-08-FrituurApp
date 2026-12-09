using FrituurApp.Orders.Domain.Entities;
using FrituurApp.Orders.Domain.Repositories;
using FrituurApp.Orders.Infrastructure.Persistence.EntityFramework.Configuration;
using FrituurApp.Shared.Infrastructure.Persistence.EntityFramework.Repositories;
namespace FrituurApp.Orders.Infrastructure.Persistence.EntityFramework.Repositories;

public sealed class EfCoreOrderRepository(OrdersDbContext context)
    : EfCoreGenericRepository<Order, OrderId, OrdersDbContext>(context), IOrderRepository;
