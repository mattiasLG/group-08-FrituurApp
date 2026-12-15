using FrituurApp.Tickets.Application.Contracts.Ports;
using FrituurApp.Tickets.Domain.Tickets;
using FrituurApp.Tickets.Infrastructure.Persistence.EntityFramework;
using FrituurApp.Tickets.Infrastructure.Persistence.EntityFramework.Configuration;
using FrituurApp.Tickets.Infrastructure.Persistence.EntityFramework.Configuration.Vendors;
using FrituurApp.Tickets.Infrastructure.Persistence.EntityFramework.Queries;
using FrituurApp.Tickets.Infrastructure.Persistence.EntityFramework.Repositories;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace FrituurApp.Tickets.Main.Modules.Persistence.EntityFramework;

public static class TicketsEFCoreServices
{
    public static IServiceCollection AddTicketsEFCoreServices(
        this IServiceCollection services,
        IConfiguration configuration
    )
    {
        return services
            .AddDbContext(configuration)
            .AddScoped<ITicketRepository, TicketRepository>()
            .AddScoped<IGetActiveTickets, GetActiveTicketsQuery>()
            .AddScoped<IGetTicketById, GetTicketByIdQuery>()
            .AddScoped<ITicketsUnitOfWork, TicketsUnitOfWork>();
    }

    public static async Task MigrateTicketsDatabaseAsync(this IServiceProvider services)
    {
        await using AsyncServiceScope scope = services.CreateAsyncScope();
        TicketsDomainDbContext context = scope.ServiceProvider.GetRequiredService<TicketsDomainDbContext>();
        await context.Database.MigrateAsync();
    }

    private static IServiceCollection AddDbContext(
        this IServiceCollection services,
        IConfiguration configuration
    )
    {
        string databaseProvider = configuration.GetValue<string>("Database:Provider") ?? "PostgreSQL";
        switch (databaseProvider)
        {
            case "PostgreSQL":
                services.AddDbContext<TicketsDomainDbContext, PostgresTicketsDomainDbContext>();
                services.AddDbContext<TicketsQueryDbContext, PostgresTicketsQueryDbContext>();
                break;
            default:
                throw new NotSupportedException($"Database provider '{databaseProvider}' is not supported.");
        }

        return services;
    }
}
