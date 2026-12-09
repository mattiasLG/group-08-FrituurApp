namespace FrituurApp.Tickets.Application.Contracts.Data;

public sealed record TicketItemData
{
    public int LineNumber { get; init; }
    public Guid ProductId { get; init; }
    public LocalizedTextData Name { get; init; } = new();
    public int Quantity { get; init; }
    public string? Portion { get; init; }
    public List<string> Extras { get; init; } = [];
    public List<string> Without { get; init; } = [];
    public string? Note { get; init; }
}
