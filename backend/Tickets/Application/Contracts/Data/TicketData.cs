namespace FrituurApp.Tickets.Application.Contracts.Data;

/// <summary>Read model of a kitchen ticket. The JSON shape is used by the kitchen app.</summary>
public sealed record TicketData
{
    public Guid Id { get; init; }
    public Guid OrderId { get; init; }
    public int OrderNumber { get; init; }
    public string Status { get; init; } = string.Empty;
    public int Version { get; init; }
    public DateTime CreatedAtUtc { get; init; }
    public DateTime? StartedAtUtc { get; init; }
    public DateTime? CompletedAtUtc { get; init; }
    public IReadOnlyList<TicketItemData> Items { get; init; } = [];
}
