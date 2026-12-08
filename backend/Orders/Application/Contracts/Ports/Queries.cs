using FrituurApp.Orders.Application.Contracts.Data;

namespace FrituurApp.Orders.Application.Contracts.Ports;

public interface IGetAllOrders
{
    public Task<IReadOnlyList<OrderData>> Fetch();
}

public interface IGetOrderById
{
    Task<OrderData> Fetch(Guid orderId);
}