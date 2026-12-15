using FrituurApp.Accounts.Application.Contracts.Data;
using FrituurApp.Accounts.Application.Contracts.Ports;
using FrituurApp.Accounts.Domain.Accounts;
using FrituurApp.Shared.Application.Contracts.Ports;

namespace FrituurApp.Accounts.Application.Accounts;

/// <summary>Self-registration is only for customers; staff accounts are created by the seeder.</summary>
public sealed class RegisterCustomer(
    IAccountsUnitOfWork uow,
    IPasswordHasher passwordHasher,
    IAccessTokenIssuer tokenIssuer,
    TimeProvider timeProvider
) : IUseCase<RegisterCustomerInput, AuthenticationData>
{
    public async Task<AuthenticationData> Execute(RegisterCustomerInput input)
    {
        ArgumentNullException.ThrowIfNull(input);
        PasswordPolicy.Ensure(input.Password);

        EmailAddress email = EmailAddress.Create(input.Email);

        if ((await uow.Repo<IAccountRepository>().ByEmail(email)).HasValue)
            throw new EmailAlreadyRegisteredException();

        Account account = Account.Register(
            email,
            input.DisplayName,
            passwordHasher.Hash(input.Password),
            Role.Customer,
            timeProvider.GetUtcNow().UtcDateTime
        );

        await uow.Save<IAccountRepository>(account);
        await uow.Do();

        return account.ToAuthenticationData(tokenIssuer.Issue(account));
    }
}
