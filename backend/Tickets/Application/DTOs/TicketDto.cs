namespace FrituurApp.Tickets.Application.DTOs;

public sealed record TicketDto(
    Guid Id,
    Guid OrderId,
    int OrderNumber,
    string Status,
    int Version,
    DateTime CreatedAtUtc,
    DateTime? StartedAtUtc,
    DateTime? CompletedAtUtc,
    IReadOnlyList<TicketItemDto> Items
);
