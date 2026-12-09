using System.ComponentModel.DataAnnotations;

namespace FrituurApp.Orders.Infrastructure.WebApi.Controllers.Orders;

public sealed record PlaceOrderLineBody(
    [Required] Guid InventoryItemId,
    [Range(1, int.MaxValue)] int Quantity
);
