using Microsoft.Extensions.Configuration;

namespace FrituurApp.Accounts.Infrastructure.Persistence.EntityFramework.Configuration.Vendors;

internal static class AccountsConnectionString
{
    public static string Build(IConfiguration configuration)
    {
        string connectionString = configuration.GetValue<string>("Database:ConnectionString")
            ?? throw new InvalidOperationException("Database:ConnectionString is missing.");
        string username = configuration.GetValue<string>("Database:Username")
            ?? throw new InvalidOperationException("Database:Username is missing (use user secrets).");
        string password = configuration.GetValue<string>("Database:Password")
            ?? throw new InvalidOperationException("Database:Password is missing (use user secrets).");

        return connectionString.Replace("{username}", username).Replace("{password}", password);
    }
}
