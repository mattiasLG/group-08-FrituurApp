using FrituurApp.Inventory.Application.Items;
using FrituurApp.Shared.Application.Contracts.Ports;
using Microsoft.AspNetCore.Mvc;

namespace FrituurApp.Inventory.Infrastructure.WebApi.Controllers.Items;

public sealed record IncreaseItemStockRequest(
    [FromBody] IncreaseItemStockBody Body,
    [FromServices] IUseCase<IncreaseItemStockInput> UseCase,
    [FromRoute] Guid ItemId
);
