using FrituurApp.Payments.Application.Contracts.Data;
using FrituurApp.Payments.Application.Payments;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.HttpResults;

namespace FrituurApp.Payments.Infrastructure.WebApi.Controllers.Payments;

public static class MakePaymentController
{
    public static async Task<Created<PaymentData>> Invoke(
        [AsParameters] MakePaymentRequest request,
        CancellationToken cancellationToken
    )
    {
        MakePaymentBody body = request.Body;

        PaymentData payment = await request.UseCase.Execute(
            new MakePaymentInput(
                body.OrderId,
                body.Amount,
                body.Method,
                body.CardNumber,
                body.Cvv,
                body.ExpiryMonth,
                body.ExpiryYear),
            cancellationToken);

        return TypedResults.Created($"/api/payments/{payment.Id}", payment);
    }
}
