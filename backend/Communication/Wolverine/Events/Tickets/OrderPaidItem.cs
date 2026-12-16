namespace FrituurApp.Tickets.Shared.IntegrationEvents;

/// <summary>One order line as the kitchen needs it. <see cref="NameEn"/> falls back to <see cref="NameNl"/>.</summary>
public sealed record OrderPaidItem(
    int LineNumber,
    Guid ProductId,
    string NameNl,
    string? NameEn,
    int Quantity,
    string? Portion,
    IReadOnlyList<string> Extras,
    IReadOnlyList<string> Without,
    string? Note
);
