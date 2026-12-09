using System.ComponentModel.DataAnnotations;

namespace FrituurApp.Inventory.Infrastructure.WebApi.Controllers.Items;

public record AddItemBody
(
    [Required] IReadOnlyDictionary<string, string> Name,
    [Required] IReadOnlyDictionary<string, string> Description,
    [Required] IReadOnlyDictionary<string, string> Ingredients,
    [Required] decimal Price,
    [Required] int StockQuantity,
    [Required] int LowStockThreshold,
    [Required] bool IsAvailable,
    [Required] IReadOnlyList<string> Allergens
);
