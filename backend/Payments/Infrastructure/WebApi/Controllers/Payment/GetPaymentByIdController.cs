using FrituurApp.Payments.Application.Contracts.Data;
using FrituurApp.Payments.Application.Payments;
using FrituurApp.Shared.Application.Contracts.Ports;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;

namespace FrituurApp.Payments.Infrastructure.WebApi.Controllers.Payment;

public record GetOderByIdRequest(
    [FromServices] IUseCase<GetPaymentByIdInput, PaymentData> UseCase,
    [FromRoute] Guid PaymentId
);
public static class GetPaymentByIdController
{
    public static async Task<Ok<PaymentData>> Invoke(
        [AsParameters] GetOderByIdRequest request
    )
    {
        GetPaymentByIdInput input = new(
            request.PaymentId
        );

        PaymentData payment = await request.UseCase.Execute(input);

        return TypedResults.Ok(payment);
    }
}