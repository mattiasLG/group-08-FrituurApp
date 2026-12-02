using FrituurApp.Payments.Domain.Enums;

namespace FrituurApp.Payments.Application.UseCases.MakePayment;

public sealed record MakePaymentCommand(
    Guid OrderId,
    decimal Amount,
    PaymentMethod Method,
    string? CardNumber = null,
    string? Cvv = null,
    int? ExpiryMonth = null,
    int? ExpiryYear = null);
