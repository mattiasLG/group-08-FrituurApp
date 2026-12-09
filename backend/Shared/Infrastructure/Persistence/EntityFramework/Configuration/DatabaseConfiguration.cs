using Microsoft.Extensions.Configuration;

namespace FrituurApp.Shared.Infrastructure.Persistence.EntityFramework.Configuration;

public static class DatabaseConfiguration
{
    /// <summary>
    /// Builds the connection string from <c>Database:ConnectionString</c>, replacing the
    /// <c>{username}</c> and <c>{password}</c> placeholders (kept in user secrets).
    /// </summary>
    public static string BuildConnectionString(this IConfiguration configuration)
    {
        string connectionString = configuration["Database:ConnectionString"]
            ?? throw new InvalidOperationException(
                "Database:ConnectionString is missing. It should be in backend/Main/appsettings.Development.json.");

        string username = configuration["Database:Username"]
            ?? throw new InvalidOperationException(
                "Database:Username is missing. Run: dotnet user-secrets set \"Database:Username\" \"<username>\" in backend/Main.");

        string password = configuration["Database:Password"]
            ?? throw new InvalidOperationException(
                "Database:Password is missing. Run: dotnet user-secrets set \"Database:Password\" \"<password>\" in backend/Main.");

        return connectionString.Replace("{username}", username).Replace("{password}", password);
    }
}
