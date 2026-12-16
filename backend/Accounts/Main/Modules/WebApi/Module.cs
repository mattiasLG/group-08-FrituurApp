using FrituurApp.Accounts.Infrastructure.WebApi;
using Microsoft.AspNetCore.Routing;

namespace FrituurApp.Accounts.Main.Modules.WebApi;

public static class AccountsWebApiModule
{
    public static IEndpointRouteBuilder AddAccountsRoutes(this IEndpointRouteBuilder endpoints)
    {
        return endpoints.MapAccountsRoutes();
    }
}
