using FrituurApp.Accounts.Infrastructure.WebApi.Controllers.Accounts;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;

namespace FrituurApp.Accounts.Infrastructure.WebApi;

public static class Routes
{
    public static IEndpointRouteBuilder MapAccountsRoutes(this IEndpointRouteBuilder app)
    {
        RouteGroupBuilder accounts = app.MapGroup("/api/accounts")
            .WithTags("Accounts")
            .WithDescription("Registration and login for customers and staff.");

        accounts.MapPost("/register", RegisterController.Invoke)
            .WithName("Register")
            .WithDescription("Register a customer account and log in")
            .AllowAnonymous();

        accounts.MapPost("/login", LoginController.Invoke)
            .WithName("Login")
            .WithDescription("Log in with e-mail address and password")
            .AllowAnonymous();

        accounts.MapGet("/me", GetMeController.Invoke)
            .WithName("GetMe")
            .WithDescription("The account of the logged-in user")
            .RequireAuthorization();

        return app;
    }
}
