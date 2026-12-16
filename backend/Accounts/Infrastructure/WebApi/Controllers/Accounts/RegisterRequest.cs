using FrituurApp.Accounts.Application.Accounts;
using FrituurApp.Accounts.Application.Contracts.Data;
using FrituurApp.Shared.Application.Contracts.Ports;
using Microsoft.AspNetCore.Mvc;

namespace FrituurApp.Accounts.Infrastructure.WebApi.Controllers.Accounts;

public sealed record RegisterRequest(
    [FromBody] RegisterBody Body,
    [FromServices] IUseCase<RegisterCustomerInput, AuthenticationData> UseCase
);
