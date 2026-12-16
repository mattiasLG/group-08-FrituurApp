using FrituurApp.Shared.Application.Contracts.Ports;
using FrituurApp.Tickets.Application.Contracts.Data;
using FrituurApp.Tickets.Application.Tickets;
using FrituurApp.Tickets.Domain.Tickets.Events;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;

namespace FrituurApp.Tickets.Main.Modules.Application;

public static class TicketsApplicationModule
{
    public static IServiceCollection AddTicketsApplicationModule(this IServiceCollection services)
    {
        services.TryAddSingleton(TimeProvider.System);

        services.AddScoped<IUseCase<GetActiveTicketsInput, IReadOnlyList<TicketData>>, GetActiveTickets>();
        services.AddScoped<IUseCase<GetTicketByIdInput, TicketData>, GetTicketById>();
        services.AddScoped<IUseCase<OpenTicketInput, TicketData>, OpenTicket>();
        services.AddScoped<IUseCase<CloseTicketInput, TicketData>, CloseTicket>();
        services.AddScoped<IUseCase<CreateTicketFromPaymentInput, TicketData>, CreateTicketFromPayment>();

        return services.RegisterPolicies();
    }

    private static IServiceCollection RegisterPolicies(this IServiceCollection services)
    {
        return services.AddScoped<IPolicy<TicketStatusChanged>, WhenTicketStatusChangedPublishIntegrationEvent>();
    }
}
