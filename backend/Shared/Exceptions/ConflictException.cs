namespace FrituurApp.Shared.Exceptions;

/// <summary>The request conflicts with the current state (e.g. a stale version). Mapped to HTTP 409.</summary>
public sealed class ConflictException(string message) : Exception(message)
{
}
