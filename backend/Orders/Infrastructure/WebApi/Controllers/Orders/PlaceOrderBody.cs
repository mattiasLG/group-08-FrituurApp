using System.ComponentModel.DataAnnotations;
using FrituurApp.Orders.Domain.Orders;

namespace FrituurApp.Orders.Infrastructure.WebApi.Controllers.Orders;

public sealed record PlaceOrderBody(
    [Required] string CustomerName,
    [Required] string CustomerEmail,
    [Required] OrderType OrderType,
    string? DeliveryAddress,
    DateTime? RequestedPickupTime,
    [Required, MinLength(1)] IReadOnlyList<PlaceOrderLineBody> Items
);
