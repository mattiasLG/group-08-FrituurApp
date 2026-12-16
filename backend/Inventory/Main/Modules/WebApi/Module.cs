using FrituurApp.Inventory.Infrastructure.WebApi;
using Microsoft.AspNetCore.Builder;

namespace FrituurApp.Inventory.Main.Modules.WebApi;

public static class WebApiModule
{
    public static WebApplication AddInventoryRoutes(
        this WebApplication webApplication
    )
    {
        webApplication.MapRoutes();
        return webApplication;
    }
}