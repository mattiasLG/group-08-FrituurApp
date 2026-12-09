using FrituurApp.Orders.Domain.Enums;

namespace FrituurApp.Orders.Application.DTOs;

public sealed record OrderCreatedDto(
    Guid OrderId,
    decimal TotalCost,
    OrderStatus Status);