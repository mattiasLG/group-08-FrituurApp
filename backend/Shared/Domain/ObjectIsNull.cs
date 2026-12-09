namespace FrituurApp.Shared.Domain;

public sealed class ObjectIsNull(string objectName) : DomainException($"{objectName} is null.");
