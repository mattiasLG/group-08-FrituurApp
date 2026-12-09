namespace FrituurApp.Tickets.Application.DTOs;

public sealed record TicketItemDto(
    int LineNumber,
    Guid ProductId,
    LocalizedTextDto Name,
    int Quantity,
    string? Portion,
    IReadOnlyList<string> Extras,
    IReadOnlyList<string> Without,
    string? Note
);
