using FrituurApp.Shared.Application.Contracts.Ports;
using FrituurApp.Orders.Application.DTOs;
using FrituurApp.Orders.Application.UseCases.GetAllOrders;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Http;

namespace FrituurApp.Orders.Infrastructure.WebApi.Controllers.Order;

[ApiController]
[Tags("Orders")]
[Route("api/orders")]
public sealed class GetAllOrdersController(IUseCase<GetAllOrdersQuery, IReadOnlyList<OrderDetailsDto>> useCase) : ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> GetAllOrders(CancellationToken cancellationToken)
    {
        var result = await useCase.Execute(new GetAllOrdersQuery(), cancellationToken);
        return Ok(result);
    }
}
