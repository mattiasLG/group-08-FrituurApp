namespace FrituurApp.Tickets.Application.UseCases.CreateTicketFromPayment;

public sealed record CreateTicketItem(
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
