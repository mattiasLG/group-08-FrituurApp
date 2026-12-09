using FrituurApp.Shared.Infrastructure.Persistence.EntityFramework.Configuration;
using FrituurApp.Shared.Infrastructure.Persistence.EntityFramework.Interceptors;
using FrituurApp.Tickets.Application.Contracts.Ports;
using FrituurApp.Tickets.Domain.Tickets;
using FrituurApp.Tickets.Infrastructure.Persistence.EntityFramework;
using FrituurApp.Tickets.Infrastructure.Persistence.EntityFramework.Configuration;
using FrituurApp.Tickets.Infrastructure.Persistence.EntityFramework.Queries;
using FrituurApp.Tickets.Infrastructure.Persistence.EntityFramework.Repositories;
using Microsoft.AspNetCore.Builder;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace FrituurApp.Tickets.Main.Modules.Persistence.EntityFramework;

public static class EFCoreServices
{
    public static IServiceCollection AddTicketsEFCoreServices(
        this IServiceCollection services,
        IConfiguration configuration
    )
    {
        return services
            .AddDbContexts(configuration)
            .AddRepositories()
            .AddQueries()
            .AddUnitOfWork();
    }

    public static async Task<WebApplication> ApplyTicketsMigrations(this WebApplication app)
    {
        await using AsyncServiceScope scope = app.Services.CreateAsyncScope();
        TicketsDbContext context = scope.ServiceProvider.GetRequiredService<TicketsDbContext>();

        await context.Database.MigrateAsync();

        return app;
    }

    private static IServiceCollection AddDbContexts(
        this IServiceCollection services,
        IConfiguration configuration
    )
    {
        services.AddDbContext<TicketsDbContext>((serviceProvider, options) => options
            .UseNpgsql(
                configuration.BuildConnectionString(),
                npgsql => npgsql.MigrationsHistoryTable("__EFMigrationsHistory", TicketsDbContext.Schema))
            .AddInterceptors(serviceProvider.GetRequiredService<PublishDomainEventsInterceptor>()));

        services.AddDbContext<TicketsQueryDbContext>(options => options
            .UseNpgsql(configuration.BuildConnectionString()));

        return services;
    }

    private static IServiceCollection AddRepositories(this IServiceCollection services)
    {
        return services.AddScoped<ITicketRepository, TicketRepository>();
    }

    private static IServiceCollection AddQueries(this IServiceCollection services)
    {
        return services
            .AddScoped<IActiveTicketsQuery, ActiveTicketsQuery>()
            .AddScoped<ITicketByIdQuery, TicketByIdQuery>();
    }

    private static IServiceCollection AddUnitOfWork(this IServiceCollection services)
    {
        return services.AddScoped<ITicketsUnitOfWork, TicketsUnitOfWork>();
    }
}
