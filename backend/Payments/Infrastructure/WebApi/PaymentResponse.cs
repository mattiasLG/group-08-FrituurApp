using FrituurApp.Payments.Application.Contracts.Data;
using FrituurApp.Payments.Application.UseCases.PayForOrder;
using FrituurApp.Payments.Domain.Entities;
using FrituurApp.Payments.Domain.Enums;

namespace FrituurApp.Payments.Infrastructure.WebApi;

/// <summary>Public payment details returned by the API.</summary>
public sealed record PaymentResponse(
    Guid PaymentId,
    Guid OrderId,
    string PaymentMethod,
    decimal Amount,
    string Status
)
{
    public static PaymentResponse From(PayForOrderOutput output)
    {
        return new PaymentResponse(
            output.PaymentId,
            output.OrderId,
            output.PaymentMethod,
            output.Amount,
            output.Status
        );
    }
}
