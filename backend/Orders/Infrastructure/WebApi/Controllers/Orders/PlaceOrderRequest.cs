using FrituurApp.Orders.Application.Orders;
using FrituurApp.Shared.Application.Contracts.Ports;
using Microsoft.AspNetCore.Mvc;

namespace FrituurApp.Orders.Infrastructure.WebApi.Controllers.Orders;

public sealed record PlaceOrderRequest(
    [FromBody] PlaceOrderBody Body,
    [FromServices] IUseCase<PlaceOrderInput, PlaceOrderOutput> UseCase
);
