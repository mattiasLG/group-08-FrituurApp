using FrituurApp.Payments.Application.Contracts.Data;
using FrituurApp.Payments.Domain.Entities;
using FrituurApp.Payments.Domain.Enums;

namespace FrituurApp.Payments.Infrastructure.WebApi;

/// <summary>Public payment details returned by the API.</summary>
public sealed record PaymentResponse(
    Guid Id,
    Guid OrderId,
    decimal Amount,
    PaymentMethod Method,
    PaymentStatus Status)
{
    public static PaymentResponse From(Payment payment) =>
        new(
            payment.Id,
            payment.OrderId,
            payment.Amount.Value,
            payment.Method,
            payment.Status);

    public static PaymentResponse From(PaymentData payment) =>
        new(
            payment.Id,
            payment.OrderId,
            payment.Amount,
            payment.Method,
            payment.Status);
}
