using FrituurApp.Payments.Domain.Payments;

namespace FrituurApp.Payments.Infrastructure.WebApi.Controllers.Payments;

public sealed record MakePaymentBody(
    Guid OrderId,
    decimal Amount,
    PaymentMethod Method,
    string? CardNumber = null,
    string? Cvv = null,
    int? ExpiryMonth = null,
    int? ExpiryYear = null
);
