namespace FrituurApp.Accounts.Infrastructure.Security;

/// <summary>Authorization policy names, e.g. <c>.RequireAuthorization(AccountPolicies.Kitchen)</c>.</summary>
public static class AccountPolicies
{
    public const string Customer = "Customer";
    public const string Admin = "Admin";

    /// <summary>Kitchen staff; an admin may use the kitchen screen too.</summary>
    public const string Kitchen = "Kitchen";
}
