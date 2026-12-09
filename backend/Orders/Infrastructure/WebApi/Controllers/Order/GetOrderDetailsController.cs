using FrituurApp.Shared.Application.Contracts.Ports;
using FrituurApp.Orders.Application.DTOs;
using FrituurApp.Orders.Application.UseCases.GetOrderDetails;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Http;

namespace FrituurApp.Orders.Infrastructure.WebApi.Controllers.Order;

[ApiController]
[Tags("Orders")]
[Route("api/orders")]
public sealed class GetOrderDetailsController(IUseCase<GetOrderDetailsQuery, OrderDetailsDto> useCase) : ControllerBase
{
    [HttpGet("{orderId:guid}", Name = nameof(GetOrderDetails))]
    public async Task<IActionResult> GetOrderDetails(
        Guid orderId,
        CancellationToken cancellationToken)
    {
        try
        {
            var result = await useCase.Execute(
                new GetOrderDetailsQuery(orderId),
                cancellationToken);
            return Ok(result);
        }
        catch (FrituurApp.Shared.Exceptions.NotFoundException exception)
        {
            return NotFound(new { message = exception.Message });
        }
    }
}
