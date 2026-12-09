using FrituurApp.Orders.Domain.Enums;

namespace FrituurApp.Orders.Application.DTOs;

public sealed record OrderDetailsDto(
    Guid OrderId,
    IReadOnlyList<OrderItemDetailsDto> Items,
    decimal TotalCost,
    string CustomerName,
    string CustomerEmail,
    OrderType Type,
    DateTime? RequestedPickupTime,
    string? DeliveryAddress,
    OrderStatus Status);

public sealed record OrderItemDetailsDto(
    Guid InventoryItemId,
    IReadOnlyDictionary<Language, string> Name,
    IReadOnlyDictionary<Language, string> Description,
    IReadOnlyDictionary<Language, string> Ingredients,
    decimal UnitPrice,
    int Quantity,
    int StockQuantity,
    decimal LineTotal,
    IReadOnlyList<Allergen> Allergens,
    bool IsAvailable);