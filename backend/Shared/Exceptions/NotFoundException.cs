namespace FrituurApp.Shared.Exceptions;

/// <summary>The requested resource does not exist. Mapped to HTTP 404.</summary>
public sealed class NotFoundException(string message) : Exception(message)
{
}
