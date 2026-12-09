using Microsoft.Extensions.Configuration;

namespace FrituurApp.Backend.Tests.TestDoubles;

internal static class TestConfiguration
{
    // Nothing in these tests opens a connection, so the credentials are never used.
    public const string ConnectionString = "Host=localhost;Database=unused;Username=unused;Password=unused";

    public static IConfiguration Create() => new ConfigurationBuilder()
        .AddInMemoryCollection(new Dictionary<string, string?>
        {
            ["Database:Provider"] = "PostgreSQL",
            ["Database:ConnectionString"] = "Host=localhost;Database=unused;Username={username};Password={password}",
            ["Database:Username"] = "unused",
            ["Database:Password"] = "unused"
        })
        .Build();
}
