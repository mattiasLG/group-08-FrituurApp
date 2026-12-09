using System.ComponentModel.DataAnnotations;
using FrituurApp.Orders.Domain.Orders;

namespace FrituurApp.Orders.Infrastructure.WebApi.Controllers.Orders;

public sealed record UpdateOrderStatusBody(
    [Required] OrderStatus NewStatus
);
