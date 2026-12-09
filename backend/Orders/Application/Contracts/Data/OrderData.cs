namespace FrituurApp.Orders.Application.Contracts.Data;

/// <summary>Read model of an order, loaded straight from the database by the query side.</summary>
public sealed record OrderData
{
    public Guid Id { get; init; }
    public IReadOnlyList<OrderItemData> Items { get; init; } = [];
    public decimal TotalCost { get; init; }
    public string CustomerName { get; init; } = string.Empty;
    public string CustomerEmail { get; init; } = string.Empty;
    public string Type { get; init; } = string.Empty;
    public DateTime? RequestedPickupTime { get; init; }
    public string? DeliveryAddress { get; init; }
    public string Status { get; init; } = string.Empty;
}
