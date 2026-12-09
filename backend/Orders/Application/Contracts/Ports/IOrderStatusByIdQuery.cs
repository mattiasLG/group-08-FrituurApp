using Aornis;
using FrituurApp.Orders.Application.Contracts.Data;

namespace FrituurApp.Orders.Application.Contracts.Ports;

public interface IOrderStatusByIdQuery
{
    Task<Optional<OrderStatusData>> Fetch(Guid orderId, CancellationToken cancellationToken = default);
}
