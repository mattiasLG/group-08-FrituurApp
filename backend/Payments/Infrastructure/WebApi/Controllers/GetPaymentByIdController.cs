using FrituurApp.Payments.Application.Contracts.Data;
using FrituurApp.Payments.Application.UseCases.GetPayment;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;

namespace FrituurApp.Payments.Infrastructure.WebApi.Controllers;

public record GetPaymentByIdRequest(
    [FromServices] GetPaymentUseCase UseCase,
    [FromRoute] Guid PaymentId
);

public static class GetPaymentByIdController
{
    public static async Task<Results<Ok<PaymentData>, NotFound>> Invoke(
        [AsParameters] GetPaymentByIdRequest request,
        CancellationToken cancellationToken
    )
    {
        GetPaymentQuery query = new(
            request.PaymentId
        );

        PaymentData? payment = await request.UseCase.HandleAsync(
            query,
            cancellationToken
        );

        if (payment is null)
            return TypedResults.NotFound();

        return TypedResults.Ok(payment);
    }
}