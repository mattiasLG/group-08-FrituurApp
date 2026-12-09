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
    UpdateOrderStatusUseCase useCase) : ControllerBase
{
    [HttpPatch("{orderId:guid}/status")]
    public async Task<IActionResult> UpdateOrderStatus(
        Guid orderId,
        [FromBody] UpdateOrderStatusRequest request,
        CancellationToken cancellationToken)
    {
        try
        {
            var result = await useCase.HandleAsync(
                new UpdateOrderStatusCommand(orderId, request.NewStatus),
                cancellationToken);
            return Ok(result);
        }
        catch (KeyNotFoundException exception)
        {
            return NotFound(new { message = exception.Message });
        }
        catch (InvalidOperationException exception)
        {
            return BadRequest(new { message = exception.Message });
        }
    }
}
