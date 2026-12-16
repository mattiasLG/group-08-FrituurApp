using FrituurApp.Orders.Domain.Orders.DomainExceptions;
using FrituurApp.Shared.Domain;

namespace FrituurApp.Orders.Domain.Orders.ValueObjects;

public sealed record CustomerInformation(string Name, string Email) : ValueObject
{
    public static CustomerInformation Create(string name, string email)
    {
        BaseDomainAsserts.EnsureNotEmpty<CustomerInformationNameIsEmpty>(name);
        name = name.Trim();
        email = email?.Trim() ?? string.Empty;
        BaseDomainAsserts.EnsureEmailIsValid(email);

        return new CustomerInformation(name, email);
    }
}