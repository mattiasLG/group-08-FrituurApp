using FrituurApp.Payments.Application.UseCases.PayForOrder;
using FrituurApp.Payments.Infrastructure.WebApi;
using FrituurApp.Shared.Exceptions;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace FrituurApp.Payments.Infrastructure.WebApi.Controllers;


[ApiController]
[Tags("Payments")]
[Route("api/payments")]
public sealed class ProcessPaymentController(
    PayForOrderUseCase useCase
) : ControllerBase
{
    [HttpPost("{paymentId:guid}/process")]
    [EndpointSummary("Process a pending payment")]
    [EndpointDescription("Attempts payment and queues a kitchen notification on success.")]
    [ProducesResponseType<PaymentResponse>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> ProcessPayment(
        Guid paymentId,
        CancellationToken cancellationToken)
    {
        try
        {
            PayForOrderOutput output = await useCase.Execute(
                new PayForOrderCommand(paymentId)
                // cancellationToken
            );

            return Ok(PaymentResponse.From(output));
        }
        catch (NotFoundException)
        {
            return NotFound();
        }
        catch (InvalidOperationException exception)
        {
            return Conflict(new { message = exception.Message });
        }
    }
}

