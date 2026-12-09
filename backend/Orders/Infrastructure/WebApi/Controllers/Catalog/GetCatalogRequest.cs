using FrituurApp.Orders.Application.Catalog;
using FrituurApp.Orders.Application.Contracts.Data;
using FrituurApp.Shared.Application.Contracts.Ports;
using Microsoft.AspNetCore.Mvc;

namespace FrituurApp.Orders.Infrastructure.WebApi.Controllers.Catalog;

public sealed record GetCatalogRequest(
    [FromServices] IUseCase<GetCatalogInput, IReadOnlyList<CatalogItemData>> UseCase
);
