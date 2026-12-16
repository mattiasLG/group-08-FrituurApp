namespace FrituurApp.Accounts.Application.Accounts;

/// <summary>Maps to 409 Conflict through the shared GlobalExceptionHandler.</summary>
public sealed class EmailAlreadyRegisteredException()
    : InvalidOperationException("An account with this e-mail address already exists.")
{
}
