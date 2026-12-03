using FrituurApp.Tickets.Application;
using FrituurApp.Tickets.Infrastructure;
using FrituurApp.Tickets.Infrastructure.Endpoints;
using FrituurApp.Tickets.Infrastructure.Persistence;
using Microsoft.AspNetCore.Routing;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using System.Runtime.CompilerServices;

namespace FrituurApp.Tickets.Main;

public static class TicketsModule
{
    public static IServiceCollection AddTicketsModule(
        this IServiceCollection services,
        IConfiguration configuration
    )
    {
        return services
            .AddTicketsApplication()
            .AddTicketsInfrastructure(configuration);
    }

    public static IEndpointRouteBuilder MapTicketsModule(this IEndpointRouteBuilder endpoints)
    {
        return endpoints.MapTicketEndpoints();
    }

    public static async Task MigrateTicketsDatabaseAsync(this IServiceProvider services)
    {
        await using var scope = services.CreateAsyncScope();
        var dbContext = scope.ServiceProvider.GetRequiredService<TicketsDbContext>();
        await dbContext.Database.MigrateAsync();
    }
}
