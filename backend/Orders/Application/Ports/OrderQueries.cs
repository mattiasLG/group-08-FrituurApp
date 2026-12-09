using FrituurApp.Orders.Application.DTOs;
namespace FrituurApp.Orders.Application.Ports;

public interface IOrdersQuery
{ Task<IReadOnlyList<OrderDetailsDto>> Fetch(CancellationToken cancellationToken = default); }
public interface IOrderDetailsQuery
{ Task<OrderDetailsDto?> Fetch(Guid id, CancellationToken cancellationToken = default); }
public interface IOrderStatusQuery
{ Task<OrderStatusDto?> Fetch(Guid id, CancellationToken cancellationToken = default); }
