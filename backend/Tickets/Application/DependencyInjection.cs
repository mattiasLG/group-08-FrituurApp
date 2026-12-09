using FrituurApp.Tickets.Application.UseCases.CloseTicket;
using FrituurApp.Tickets.Application.UseCases.CreateTicketFromPayment;
using FrituurApp.Tickets.Application.UseCases.GetActiveTickets;
using FrituurApp.Tickets.Application.UseCases.GetTicketById;
using FrituurApp.Tickets.Application.UseCases.OpenTicket;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;

namespace FrituurApp.Tickets.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddTicketsApplication(this IServiceCollection services)
    {
        services.TryAddSingleton(TimeProvider.System);

        services.AddScoped<CreateTicketFromPaymentUseCase>();
        services.AddScoped<OpenTicketUseCase>();
        services.AddScoped<CloseTicketUseCase>();
        services.AddScoped<GetActiveTicketsUseCase>();
        services.AddScoped<GetTicketByIdUseCase>();

        return services;
    }
}
