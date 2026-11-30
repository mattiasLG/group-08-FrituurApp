namespace FrituurApp.Inventory.Application.DTOs;

public sealed record ItemStockDto(
    Guid Id,
    IReadOnlyDictionary<string, string> Name,
    int StockQuantity,
    int LowStockThreshold,
    bool IsAvailable,
    bool IsLowStock,
    bool IsOrderable);