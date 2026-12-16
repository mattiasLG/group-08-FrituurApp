using FrituurApp.Accounts.Application.Accounts;
using FrituurApp.Accounts.Application.Contracts.Data;
using FrituurApp.Shared.Application.Contracts.Ports;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;

namespace FrituurApp.Accounts.Infrastructure.Persistence.EntityFramework.Seeders;

/// <summary>Creates the staff accounts listed under 'Accounts:Staff'. Staff cannot register themselves.</summary>
public sealed class StaffAccountsSeeder(
    IConfiguration configuration,
    IUseCase<EnsureStaffAccountInput, AccountData> ensureStaffAccount,
    ILogger<StaffAccountsSeeder> logger
)
{
    public async Task Seed()
    {
        List<StaffAccountOptions> staff = configuration.GetSection("Accounts:Staff").Get<List<StaffAccountOptions>>() ?? [];

        if (staff.Count == 0)
        {
            logger.LogInformation("No staff accounts configured under Accounts:Staff.");
            return;
        }

        foreach (StaffAccountOptions member in staff)
        {
            AccountData account = await ensureStaffAccount.Execute(
                new EnsureStaffAccountInput(member.Email, member.DisplayName, member.Password, member.Role));

            logger.LogInformation("Staff account {Email} ({Role}) is ready.", account.Email, account.Role);
        }
    }
}
