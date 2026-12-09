using FrituurApp.Payments.Application.Contracts.Data;
using FrituurApp.Payments.Application.Payments;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.HttpResults;

namespace FrituurApp.Payments.Infrastructure.WebApi.Controllers.Payments;

public static class ProcessPaymentController
{
    public static async Task<Ok<PaymentData>> Invoke(
        [AsParameters] ProcessPaymentRequest request,
        CancellationToken cancellationToken
    )
    {
        PaymentData payment = await request.UseCase.Execute(new PayForOrderInput(request.Id), cancellationToken);

        return TypedResults.Ok(payment);
    }
}
