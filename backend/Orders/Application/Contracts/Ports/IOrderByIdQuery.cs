using Aornis;
using FrituurApp.Orders.Application.Contracts.Data;

namespace FrituurApp.Orders.Application.Contracts.Ports;

public interface IOrderByIdQuery
{
    Task<Optional<OrderData>> Fetch(Guid orderId, CancellationToken cancellationToken = default);
}
