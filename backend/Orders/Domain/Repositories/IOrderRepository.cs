using FrituurApp.Shared.Domain;
using FrituurApp.Orders.Domain.Entities;
namespace FrituurApp.Orders.Domain.Repositories;

public interface IOrderRepository : IRepository<Order, OrderId> { }
