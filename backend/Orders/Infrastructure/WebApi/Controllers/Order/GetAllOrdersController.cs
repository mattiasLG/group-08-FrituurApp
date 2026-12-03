using FrituurApp.Orders.Application.UseCases.GetAllOrders;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Http;

namespace FrituurApp.Orders.Infrastructure.WebApi.Controllers.Order;

[ApiController]
[Tags("Orders")]
[Route("api/orders")]
public sealed class GetAllOrdersController(GetAllOrdersUseCase useCase) : ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> GetAllOrders(CancellationToken cancellationToken)
    {
        var result = await useCase.HandleAsync(cancellationToken);
        return Ok(result);
    }
}
