using FrituurApp.Shared.Application.Contracts.Ports;
using FrituurApp.Tickets.Application.Contracts.Data;
using FrituurApp.Tickets.Application.Contracts.Ports;
using FrituurApp.Tickets.Application.Tickets;
using FrituurApp.Tickets.Infrastructure.Messaging.IntegrationEvents.Payments.Controllers;
using FrituurApp.Tickets.Infrastructure.Messaging.IntegrationEvents.Publishers;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Wolverine;

namespace FrituurApp.Tickets.Main.Modules.Messaging.IntegrationEvents;

/// <summary>
/// Kitchen messaging over Wolverine. The host must call <c>AddWolverine</c> once; this module only adds the kitchen part:
/// it publishes <c>TicketStatusChangedIntegrationEvent</c> and handles <c>OrderPaidIntegrationEvent</c>.
/// </summary>
public static class IntegrationEventModule
{
    public static IServiceCollection AddTicketsIntegrationEventModule(
        this IServiceCollection services,
        IConfiguration _configuration
    )
    {
        services.AddScoped<ITicketStatusPublisher, WolverineTicketStatusPublisher>();

        services.ConfigureWolverine(options =>
        {
            // Wolverine only scans the host assembly by default: let it find the kitchen handlers too.
            options.Discovery.IncludeAssembly(typeof(WhenOrderPaidCreateTicket).Assembly);

            // The use case depends on scoped EF Core services that are registered with a factory.
            options.CodeGeneration.AlwaysUseServiceLocationFor<IUseCase<CreateTicketFromPaymentInput, TicketData>>();
        });

        return services;
    }
}
