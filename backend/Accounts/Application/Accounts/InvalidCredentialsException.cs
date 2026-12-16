namespace FrituurApp.Accounts.Application.Accounts;

/// <summary>
/// Maps to 401 Unauthorized through the shared GlobalExceptionHandler. The message is the same for an
/// unknown e-mail address and a wrong password, so it does not reveal which accounts exist.
/// </summary>
public sealed class InvalidCredentialsException()
    : UnauthorizedAccessException("The e-mail address or password is not correct.")
{
}
