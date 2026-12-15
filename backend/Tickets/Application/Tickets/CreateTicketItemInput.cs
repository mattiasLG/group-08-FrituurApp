namespace FrituurApp.Tickets.Application.Tickets;

public sealed record CreateTicketItemInput(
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
