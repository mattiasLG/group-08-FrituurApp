using FrituurApp.Accounts.Application.Accounts;
using FrituurApp.Accounts.Application.Contracts.Data;
using FrituurApp.Shared.Application.Contracts.Ports;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;

namespace FrituurApp.Accounts.Main.Modules.Application;

public static class AccountsApplicationModule
{
    public static IServiceCollection AddAccountsApplicationModule(this IServiceCollection services)
    {
        services.TryAddSingleton(TimeProvider.System);

        services.AddScoped<IUseCase<RegisterCustomerInput, AuthenticationData>, RegisterCustomer>();
        services.AddScoped<IUseCase<LoginInput, AuthenticationData>, Login>();
        services.AddScoped<IUseCase<GetAccountByIdInput, AccountData>, GetAccountById>();
        services.AddScoped<IUseCase<EnsureStaffAccountInput, AccountData>, EnsureStaffAccount>();

        return services;
    }
}
