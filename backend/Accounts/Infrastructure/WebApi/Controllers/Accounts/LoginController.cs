using FrituurApp.Accounts.Application.Accounts;
using FrituurApp.Accounts.Application.Contracts.Data;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.HttpResults;

namespace FrituurApp.Accounts.Infrastructure.WebApi.Controllers.Accounts;

public static class LoginController
{
    public static async Task<Ok<AuthenticationData>> Invoke(
        [AsParameters] LoginRequest request
    )
    {
        AuthenticationData result = await request.UseCase.Execute(
            new LoginInput(request.Body.Email, request.Body.Password)
        );

        return TypedResults.Ok(result);
    }
}
