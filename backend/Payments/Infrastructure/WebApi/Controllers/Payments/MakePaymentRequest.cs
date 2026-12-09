using FrituurApp.Payments.Application.Contracts.Data;
using FrituurApp.Payments.Application.Payments;
using FrituurApp.Shared.Application.Contracts.Ports;
using Microsoft.AspNetCore.Mvc;

namespace FrituurApp.Payments.Infrastructure.WebApi.Controllers.Payments;

public sealed record MakePaymentRequest(
    [FromBody] MakePaymentBody Body,
    [FromServices] IUseCase<MakePaymentInput, PaymentData> UseCase
);
