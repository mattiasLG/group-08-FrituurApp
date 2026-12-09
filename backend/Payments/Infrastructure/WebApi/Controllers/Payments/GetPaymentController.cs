using FrituurApp.Payments.Application.Contracts.Data;
using FrituurApp.Payments.Application.Payments;
using FrituurApp.Shared.Exceptions;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.HttpResults;

namespace FrituurApp.Payments.Infrastructure.WebApi.Controllers.Payments;

public static class GetPaymentController
{
    public static async Task<Ok<PaymentData>> Invoke(
        [AsParameters] GetPaymentRequest request,
        CancellationToken cancellationToken
    )
    {
        PaymentData payment = (await request.UseCase.Execute(new GetPaymentInput(request.Id), cancellationToken))
            .OrElseThrow(() => new NotFoundException($"Payment {request.Id} was not found."));

        return TypedResults.Ok(payment);
    }
}
