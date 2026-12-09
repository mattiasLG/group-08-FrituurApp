using FrituurApp.Inventory.Application.Items;
using FrituurApp.Shared.Application.Contracts.Ports;
using Microsoft.AspNetCore.Mvc;

namespace FrituurApp.Inventory.Infrastructure.WebApi.Controllers.Items;

public sealed record DecreaseItemStockRequest(
    [FromBody] DecreaseItemStockBody Body,
    [FromServices] IUseCase<DecreaseItemStockInput> UseCase,
    [FromRoute] Guid ItemId
);
