using System.ComponentModel.DataAnnotations;

namespace FrituurApp.Inventory.Infrastructure.WebApi.Controllers.Items;

public record DecreaseItemStockBody(
    [Required] int Amount
);
