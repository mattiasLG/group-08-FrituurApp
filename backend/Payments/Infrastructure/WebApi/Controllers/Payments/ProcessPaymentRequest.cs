using FrituurApp.Payments.Application.Contracts.Data;
using FrituurApp.Payments.Application.Payments;
using FrituurApp.Shared.Application.Contracts.Ports;
using Microsoft.AspNetCore.Mvc;

namespace FrituurApp.Payments.Infrastructure.WebApi.Controllers.Payments;

public sealed record ProcessPaymentRequest(
    [FromRoute] Guid Id,
    [FromServices] IUseCase<PayForOrderInput, PaymentData> UseCase
);
