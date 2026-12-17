using DashboardWolverine;
using FrituurApp.Shared.Domain;
using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Wolverine;
using Wolverine.EntityFrameworkCore;
using Wolverine.Http;
using Wolverine.Postgresql;

namespace FrituurApp.Communication.Wolverine;

public static class CommunicationModuleExtensions
{
    public static WolverineOptions AddCommunicationModule(
        this WolverineOptions options,
        IConfiguration configuration)
    {
        options.ServiceName = "FrituurApp";

        var connectionString =
            configuration.GetConnectionString("Wolverine")
            ?? throw new InvalidOperationException(
                "Wolverine connection string is missing.");

        options.PersistMessagesWithPostgresql(
            connectionString,
            "wolverine"
        );

        options.UseEntityFrameworkCoreTransactions();

        options.PublishDomainEventsFromEntityFrameworkCore<IAggregateRoot>(
            x => x.DomainEvents
        );

        return options;
    }

    public static WolverineOptions AddPersistenceMessaging(
        this WolverineOptions options,
        IConfiguration configuration)
    {
        var connectionString =
            configuration.GetConnectionString("Wolverine");

        if (string.IsNullOrWhiteSpace(connectionString))
        {
            throw new InvalidOperationException(
                "Missing connection string: ConnectionStrings:Wolverine");
        }

        options.PersistMessagesWithPostgresql(
            connectionString,
            schemaName: "wolverine");

        return options;
    }

    public static IServiceCollection AddWolverineDashboardModule(
    this IServiceCollection services,
    IConfiguration configuration)
    {
        var connectionString =
            configuration.GetConnectionString("Wolverine")
            ?? throw new InvalidOperationException(
                "Wolverine connection string is missing.");

        services.AddControllers();

        services.AddMonitoringDashboard(options =>
        {
            options.WolverineConnectionString = connectionString;
            options.Schema = "wolverine";
            options.RoutePrefix = "/wolverine";
            options.DashboardTitle = "FrituurApp - Wolverine";
            options.EnableAutoRefresh = true;
            options.AutoRefreshIntervalSeconds = 30;
        });

        return services;
    }

    public static WebApplication UseWolverineDashboardModule(
        this WebApplication app)
    {
        app.UseMonitoringDashboard();

        app.MapControllers();

        return app;
    }
}