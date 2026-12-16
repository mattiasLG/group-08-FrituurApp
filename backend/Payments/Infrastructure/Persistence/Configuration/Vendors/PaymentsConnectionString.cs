using Microsoft.Extensions.Configuration;

namespace FrituurApp.Payments.Infrastructure.Persistence.Configuration.Vendors;

internal static class PaymentsConnectionString
{
    public static string Build(IConfiguration configuration)
    {
        string connectionString = configuration["Payments:Database:ConnectionString"]
            ?? throw new InvalidOperationException("Payments:Database:ConnectionString is missing.");

        string? username = configuration["Payments:Database:Username"];
        string? password = configuration["Payments:Database:Password"];

        if (connectionString.Contains("{username}", StringComparison.Ordinal) && username is null)
            throw new InvalidOperationException("Payments:Database:Username is missing.");

        if (connectionString.Contains("{password}", StringComparison.Ordinal) && password is null)
            throw new InvalidOperationException("Payments:Database:Password is missing.");

        return connectionString
            .Replace("{username}", username ?? string.Empty, StringComparison.Ordinal)
            .Replace("{password}", password ?? string.Empty, StringComparison.Ordinal);
    }
}
