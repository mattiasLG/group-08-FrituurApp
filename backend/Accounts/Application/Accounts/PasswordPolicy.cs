namespace FrituurApp.Accounts.Application.Accounts;

public static class PasswordPolicy
{
    public const int MinLength = 8;
    public const int MaxLength = 128;

    /// <exception cref="ArgumentException">Maps to 422 through the shared GlobalExceptionHandler.</exception>
    public static void Ensure(string? password)
    {
        if (string.IsNullOrEmpty(password) || password.Length < MinLength)
            throw new ArgumentException($"A password needs at least {MinLength} characters.", nameof(password));

        if (password.Length > MaxLength)
            throw new ArgumentException($"A password can have at most {MaxLength} characters.", nameof(password));
    }
}
