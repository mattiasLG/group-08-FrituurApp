using FrituurApp.Tickets.Application;
using FrituurApp.Tickets.Infrastructure;
using FrituurApp.Tickets.Application.UseCases.CreateTicketFromPayment;
using FrituurApp.Tickets.Infrastructure.Endpoints;
using FrituurApp.Tickets.Infrastructure.Messaging;
using FrituurApp.Tickets.Infrastructure.Persistence;
using Microsoft.AspNetCore.Routing;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Wolverine;

namespace FrituurApp.Tickets.Main;

public static class TicketsModule
{
    public static IServiceCollection AddTicketsModule(
        this IServiceCollection services,
        IConfiguration configuration
    )
    {
        services.ConfigureWolverine(options =>
        {
            // Wolverine only scans the host assembly by default: let it find the kitchen message handlers too.
            options.Discovery.IncludeAssembly(typeof(WhenOrderPaidCreateTicket).Assembly);

            // The use case needs the EF Core DbContext (registered with a factory), so resolve it from the container.
            options.CodeGeneration.AlwaysUseServiceLocationFor<CreateTicketFromPaymentUseCase>();
        });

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
