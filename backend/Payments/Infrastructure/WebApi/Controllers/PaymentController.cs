using System.ComponentModel.DataAnnotations;
using FrituurApp.Payments.Application.UseCases.PayForOrder;
using FrituurApp.Shared.Application.Contracts.Ports;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;

namespace FrituurApp.Payments.Infrastructure.WebApi.Controllers;

public record PayForOrderRequest
(
    [FromBody] PayForOrderBody Body,
    [FromServices] IUseCase<PayForOrderCommand, PayForOrderOutput> UseCase
);

public static class PayForOrderController
{
    public static async Task<Results<Ok<PayForOrderOutput>, BadRequest>> Invoke(
        [AsParameters] PayForOrderRequest request
    )
    {
        PayForOrderCommand command = new(
            request.Body.PaymentId
        );

        PayForOrderOutput output = await request.UseCase.Execute(command);

        return TypedResults.Ok(output);
    }
}

public record PayForOrderBody
(
    [Required] Guid PaymentId
);
