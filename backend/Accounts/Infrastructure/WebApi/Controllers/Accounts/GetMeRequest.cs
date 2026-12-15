using System.Security.Claims;
using FrituurApp.Accounts.Application.Accounts;
using FrituurApp.Accounts.Application.Contracts.Data;
using FrituurApp.Shared.Application.Contracts.Ports;
using Microsoft.AspNetCore.Mvc;

namespace FrituurApp.Accounts.Infrastructure.WebApi.Controllers.Accounts;

public sealed record GetMeRequest(
    ClaimsPrincipal User,
    [FromServices] IUseCase<GetAccountByIdInput, AccountData> UseCase
);
