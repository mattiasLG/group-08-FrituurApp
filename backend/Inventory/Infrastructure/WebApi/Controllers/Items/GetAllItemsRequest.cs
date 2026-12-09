using FrituurApp.Inventory.Application.Contracts.Data;
using FrituurApp.Inventory.Application.Items;
using FrituurApp.Shared.Application.Contracts.Ports;
using Microsoft.AspNetCore.Mvc;

namespace FrituurApp.Inventory.Infrastructure.WebApi.Controllers.Items;

public record GetAllItemsRequest(
    [FromServices] IUseCase<GetAllItemsInput, IReadOnlyList<ItemData>> UseCase
);
