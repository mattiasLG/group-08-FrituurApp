using FrituurApp.Accounts.Application.Accounts;
using FrituurApp.Accounts.Application.Contracts.Data;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.HttpResults;

namespace FrituurApp.Accounts.Infrastructure.WebApi.Controllers.Accounts;

public static class RegisterController
{
    public static async Task<Created<AuthenticationData>> Invoke(
        [AsParameters] RegisterRequest request
    )
    {
        AuthenticationData result = await request.UseCase.Execute(
            new RegisterCustomerInput(request.Body.Email, request.Body.DisplayName, request.Body.Password)
        );

        return TypedResults.Created("/api/accounts/me", result);
    }
}
