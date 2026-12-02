using FrituurApp.Orders.Domain.Enums;

namespace FrituurApp.Orders.Application.DTOs;

public sealed record OrderStatusDto(
    Guid OrderId,
    OrderStatus Status);