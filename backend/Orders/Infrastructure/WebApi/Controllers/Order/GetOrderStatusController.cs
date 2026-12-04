using FrituurApp.Orders.Application.UseCases.GetOrderStatus;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Http;

namespace FrituurApp.Orders.Infrastructure.WebApi.Controllers.Order;

[ApiController]
[Tags("Orders")]
[Route("api/orders")]
public sealed class GetOrderStatusController(GetOrderStatusUseCase useCase) : ControllerBase
{
    [HttpGet("{orderId:guid}/status")]
    public async Task<IActionResult> GetOrderStatus(
        Guid orderId,
        CancellationToken cancellationToken)
    {
        try
        {
            var result = await useCase.HandleAsync(
                new GetOrderStatusQuery(orderId),
                cancellationToken);
            return Ok(result);
        }
        catch (InvalidOperationException exception)
        {
            return NotFound(new { message = exception.Message });
        }
    }
}
