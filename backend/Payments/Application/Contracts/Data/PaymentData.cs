using FrituurApp.Payments.Domain.Enums;

namespace FrituurApp.Payments.Application.Contracts.Data;

public sealed record PaymentData
{
    public Guid Id { get; init; }
    public Guid OrderId { get; init; }
    public decimal Amount { get; init; }
    public string Method { get; init; } = string.Empty;
    public string Status { get; init; } = string.Empty;
}
