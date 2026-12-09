using FrituurApp.Shared.Application.Contracts.Ports;
using FrituurApp.Orders.Application.DTOs;
using FrituurApp.Orders.Application.UseCases.UpdateOrderStatus;
using FrituurApp.Orders.Domain.Enums;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Http;

namespace FrituurApp.Orders.Infrastructure.WebApi.Controllers.Order;

public sealed record UpdateOrderStatusRequest(OrderStatus NewStatus);

[ApiController]
[Tags("Orders")]
[Route("api/orders")]
public sealed class UpdateOrderStatusController(
    IUseCase<UpdateOrderStatusCommand, OrderStatusDto> useCase) : ControllerBase
{
    [HttpPatch("{orderId:guid}/status")]
    public async Task<IActionResult> UpdateOrderStatus(
        Guid orderId,
        [FromBody] UpdateOrderStatusRequest request,
        CancellationToken cancellationToken)
    {
        try
        {
            var result = await useCase.Execute(
                new UpdateOrderStatusCommand(orderId, request.NewStatus),
                cancellationToken);
            return Ok(result);
        }
        catch (FrituurApp.Shared.Exceptions.NotFoundException exception)
        {
            return NotFound(new { message = exception.Message });
        }
        catch (InvalidOperationException exception)
        {
            return BadRequest(new { message = exception.Message });
        }
    }
}
