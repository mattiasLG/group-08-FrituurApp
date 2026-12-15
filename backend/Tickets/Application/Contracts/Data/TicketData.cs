namespace FrituurApp.Tickets.Application.Contracts.Data;

public sealed record TicketData(
    Guid Id,
    Guid OrderId,
    int OrderNumber,
    string Status,
    int Version,
    DateTime CreatedAtUtc,
    DateTime? StartedAtUtc,
    DateTime? CompletedAtUtc,
    IReadOnlyList<TicketItemData> Items
);
