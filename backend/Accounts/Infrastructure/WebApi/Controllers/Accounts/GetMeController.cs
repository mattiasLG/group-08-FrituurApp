using FrituurApp.Accounts.Application.Accounts;
using FrituurApp.Accounts.Application.Contracts.Data;
using FrituurApp.Accounts.Infrastructure.Security;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.HttpResults;

namespace FrituurApp.Accounts.Infrastructure.WebApi.Controllers.Accounts;

public static class GetMeController
{
    public static async Task<Results<Ok<AccountData>, UnauthorizedHttpResult>> Invoke(
        [AsParameters] GetMeRequest request
    )
    {
        if (!Guid.TryParse(request.User.FindFirst(AccountClaimTypes.Subject)?.Value, out Guid accountId))
            return TypedResults.Unauthorized();

        return TypedResults.Ok(await request.UseCase.Execute(new GetAccountByIdInput(accountId)));
    }
}
