using FrituurApp.Payments.Domain.Payments;

namespace FrituurApp.Payments.Application.Payments;

/// <summary>Payment details supplied when creating a pending payment.</summary>
public sealed record MakePaymentInput(
    Guid OrderId,
    decimal Amount,
    PaymentMethod Method,
    string? CardNumber = null,
    string? Cvv = null,
    int? ExpiryMonth = null,
    int? ExpiryYear = null
);
