using FrituurApp.Payments.Domain.Enums;

namespace FrituurApp.Payments.Application.UseCases.MakePayment;

/// <summary>Payment details supplied when creating a pending payment.</summary>
public sealed record MakePaymentCommand(
    Guid OrderId,
    decimal Amount,
    PaymentMethod Method,
    string? CardNumber = null,
    string? Cvv = null,
    int? ExpiryMonth = null,
    int? ExpiryYear = null);
