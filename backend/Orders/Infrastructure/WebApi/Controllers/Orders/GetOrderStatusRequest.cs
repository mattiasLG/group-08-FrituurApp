using Aornis;
using FrituurApp.Orders.Application.Contracts.Data;
using FrituurApp.Orders.Application.Orders;
using FrituurApp.Shared.Application.Contracts.Ports;
using Microsoft.AspNetCore.Mvc;

namespace FrituurApp.Orders.Infrastructure.WebApi.Controllers.Orders;

public sealed record GetOrderStatusRequest(
    [FromRoute] Guid OrderId,
    [FromServices] IUseCase<GetOrderStatusInput, Optional<OrderStatusData>> UseCase
);
