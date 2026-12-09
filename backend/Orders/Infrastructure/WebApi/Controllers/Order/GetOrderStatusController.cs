using FrituurApp.Shared.Application.Contracts.Ports;
using FrituurApp.Orders.Application.DTOs;
using FrituurApp.Orders.Application.UseCases.GetOrderStatus;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Http;

namespace FrituurApp.Orders.Infrastructure.WebApi.Controllers.Order;

[ApiController]
[Tags("Orders")]
[Route("api/orders")]
public sealed class GetOrderStatusController(IUseCase<GetOrderStatusQuery, OrderStatusDto> useCase) : ControllerBase
{
    [HttpGet("{orderId:guid}/status")]
    public async Task<IActionResult> GetOrderStatus(
        Guid orderId,
        CancellationToken cancellationToken)
    {
        try
        {
            var result = await useCase.Execute(
                new GetOrderStatusQuery(orderId),
                cancellationToken);
            return Ok(result);
        }
        catch (FrituurApp.Shared.Exceptions.NotFoundException exception)
        {
            return NotFound(new { message = exception.Message });
        }
    }
}
