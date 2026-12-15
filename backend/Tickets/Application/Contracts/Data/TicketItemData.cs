namespace FrituurApp.Tickets.Application.Contracts.Data;

public sealed record TicketItemData(
    int LineNumber,
    Guid ProductId,
    LocalizedTextData Name,
    int Quantity,
    string? Portion,
    IReadOnlyList<string> Extras,
    IReadOnlyList<string> Without,
    string? Note
);
