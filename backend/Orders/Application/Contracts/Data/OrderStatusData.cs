namespace FrituurApp.Orders.Application.Contracts.Data;

public sealed record OrderStatusData
{
    public Guid Id { get; init; }
    public string Status { get; init; } = string.Empty;
}
