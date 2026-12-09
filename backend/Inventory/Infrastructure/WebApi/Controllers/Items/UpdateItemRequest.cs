using FrituurApp.Inventory.Application.Items;
using FrituurApp.Shared.Application.Contracts.Ports;
using Microsoft.AspNetCore.Mvc;

namespace FrituurApp.Inventory.Infrastructure.WebApi.Controllers.Items;

public record UpdateItemRequest
(
    [FromBody] UpdateItemBody Body,
    [FromServices] IUseCase<UpdateItemInput, Guid> UseCase,
    [FromRoute] Guid ItemId
);
