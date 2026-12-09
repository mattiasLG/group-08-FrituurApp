using FrituurApp.Payments.Application.UseCases.GetPayment;
using FrituurApp.Payments.Application.UseCases.MakePayment;
using FrituurApp.Payments.Infrastructure.WebApi;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace FrituurApp.Payments.Infrastructure.WebApi.Controllers;

[ApiController]
[Tags("Payments")]
[Route("api/payments")]
public sealed class PaymentController(
    MakePaymentUseCase makePaymentUseCase,
    GetPaymentUseCase getPaymentUseCase) : ControllerBase
{
    [HttpPost]
    [EndpointSummary("Create a pending payment")]
    [EndpointDescription("Creates a payment for an order and returns its public status.")]
    [ProducesResponseType<PaymentResponse>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> MakePayment(
        [FromBody] MakePaymentCommand command,
        CancellationToken cancellationToken)
    {
        try
        {
            var payment = await makePaymentUseCase.HandleAsync(command, cancellationToken);
            return CreatedAtAction(
                nameof(GetPayment),
                new { paymentId = payment.Id },
                PaymentResponse.From(payment));
        }
        catch (ArgumentException exception)
        {
            return BadRequest(new { message = exception.Message });
        }
    }

    [HttpGet("{paymentId:guid}", Name = nameof(GetPayment))]
    [EndpointSummary("Get payment status")]
    [EndpointDescription("Returns the public status and amount for a payment.")]
    [ProducesResponseType<PaymentResponse>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetPayment(
        Guid paymentId,
        CancellationToken cancellationToken)
    {
        var payment = await getPaymentUseCase.HandleAsync(
            new GetPaymentQuery(paymentId),
            cancellationToken);

        return payment is null
            ? NotFound()
            : Ok(PaymentResponse.From(payment));
    }
}
