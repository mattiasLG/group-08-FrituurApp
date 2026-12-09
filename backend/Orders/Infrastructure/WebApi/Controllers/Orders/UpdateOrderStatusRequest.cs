using FrituurApp.Orders.Application.Contracts.Data;
using FrituurApp.Orders.Application.Orders;
using FrituurApp.Shared.Application.Contracts.Ports;
using Microsoft.AspNetCore.Mvc;

namespace FrituurApp.Orders.Infrastructure.WebApi.Controllers.Orders;

public sealed record UpdateOrderStatusRequest(
    [FromRoute] Guid OrderId,
    [FromBody] UpdateOrderStatusBody Body,
    [FromServices] IUseCase<UpdateOrderStatusInput, OrderStatusData> UseCase
);
