using FrituurApp.Payments.Application.Contracts.Data;
using FrituurApp.Payments.Application.Payments;
using FrituurApp.Shared.Application.Contracts.Ports;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;

namespace FrituurApp.Payments.Infrastructure.WebApi.Controllers.Payment;

public record GetAllPaymentsRequest(
    [FromServices] IUseCase<GetAllPaymentsInput, IReadOnlyList<PaymentData>> UseCase
);
public static class GetAllPaymentsController
{
    public static async Task<Ok<IReadOnlyList<PaymentData>>> Invoke(
        [AsParameters] GetAllPaymentsRequest request
    )
    {
        GetAllPaymentsInput input = new();

        IReadOnlyList<PaymentData> payments = await request.UseCase.Execute(input);

        return TypedResults.Ok(payments);
    }
}