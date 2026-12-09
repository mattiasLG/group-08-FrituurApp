using FrituurApp.Shared.Domain;

namespace FrituurApp.Orders.Domain.Orders;

public interface IOrderRepository : IRepository<Order, OrderId>
{
}
