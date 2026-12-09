using FrituurApp.Orders.Application.Contracts.Data;
using FrituurApp.Orders.Application.Orders;
using FrituurApp.Shared.Application.Contracts.Ports;
using Microsoft.AspNetCore.Mvc;

namespace FrituurApp.Orders.Infrastructure.WebApi.Controllers.Orders;

public sealed record GetAllOrdersRequest(
    [FromServices] IUseCase<GetAllOrdersInput, IReadOnlyList<OrderData>> UseCase
);
