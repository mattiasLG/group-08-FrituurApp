namespace FrituurApp.Payments.Application.Contracts.Data;

public sealed record PaymentData(
    Guid Id,
    Guid OrderId,
    decimal Amount,
    string? Method,
    string Status,
    string? ProviderReference
);