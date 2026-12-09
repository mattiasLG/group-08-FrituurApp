using FrituurApp.Tickets.Application.Ports;
using FrituurApp.Tickets.Domain.Repositories;
using FrituurApp.Tickets.Infrastructure.Messaging;
using FrituurApp.Tickets.Infrastructure.Persistence;
using FrituurApp.Tickets.Infrastructure.Persistence.Repositories;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace FrituurApp.Tickets.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddTicketsInfrastructure(
        this IServiceCollection services,
        IConfiguration configuration
    )
    {
        var connectionString = BuildConnectionString(configuration);

        services.AddDbContext<TicketsDbContext>(options =>
            options.UseNpgsql(
                connectionString,
                npgsql =>
                    npgsql.MigrationsHistoryTable("__EFMigrationsHistory", TicketsDbContext.Schema)
            )
        );

        services.AddScoped<ITicketRepository, TicketRepository>();
        services.AddScoped<ITicketsUnitOfWork, TicketsUnitOfWork>();
        services.AddScoped<ITicketStatusPublisher, LoggingTicketStatusPublisher>();

        return services;
    }

    private static string BuildConnectionString(IConfiguration configuration)
    {
        var connectionString =
            configuration["Database:ConnectionString"]
            ?? throw new InvalidOperationException(
                "Database:ConnectionString is missing. It should be in backend/Main/appsettings.Development.json."
            );

        var username =
            configuration["Database:Username"]
            ?? throw new InvalidOperationException(
                "Database:Username is missing. Run: dotnet user-secrets set \"Database:Username\" \"<username>\" in backend/Main."
            );

        var password =
            configuration["Database:Password"]
            ?? throw new InvalidOperationException(
                "Database:Password is missing. Run: dotnet user-secrets set \"Database:Password\" \"<password>\" in backend/Main."
            );

        return connectionString.Replace("{username}", username).Replace("{password}", password);
    }
}
