using FrituurApp.Orders.Application.UseCases.GetOrderDetails;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Http;

namespace FrituurApp.Orders.Infrastructure.WebApi.Controllers.Order;

[ApiController]
[Tags("Orders")]
[Route("api/orders")]
public sealed class GetOrderDetailsController(GetOrderDetailsUseCase useCase) : ControllerBase
{
    [HttpGet("{orderId:guid}", Name = nameof(GetOrderDetails))]
    public async Task<IActionResult> GetOrderDetails(
        Guid orderId,
        CancellationToken cancellationToken)
    {
        try
        {
            var result = await useCase.HandleAsync(
                new GetOrderDetailsQuery(orderId),
                cancellationToken);
            return Ok(result);
        }
        catch (InvalidOperationException exception)
        {
            return NotFound(new { message = exception.Message });
        }
    }
}
