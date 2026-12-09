using FrituurApp.Inventory.Application.Items;
using FrituurApp.Shared.Application.Contracts.Ports;
using Microsoft.AspNetCore.Mvc;

namespace FrituurApp.Inventory.Infrastructure.WebApi.Controllers.Items;

public record DeleteItemRequest(
    [FromServices] IUseCase<DeleteItemInput> UseCase,
    [FromRoute] Guid ItemId
);
