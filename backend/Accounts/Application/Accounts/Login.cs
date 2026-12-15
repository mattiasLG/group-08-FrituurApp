using Aornis;
using FrituurApp.Accounts.Application.Contracts.Data;
using FrituurApp.Accounts.Application.Contracts.Ports;
using FrituurApp.Accounts.Domain.Accounts;
using FrituurApp.Shared.Application.Contracts.Ports;
using FrituurApp.Shared.Domain;

namespace FrituurApp.Accounts.Application.Accounts;

public sealed class Login(
    IAccountsUnitOfWork uow,
    IPasswordHasher passwordHasher,
    IAccessTokenIssuer tokenIssuer
) : IUseCase<LoginInput, AuthenticationData>
{
    public async Task<AuthenticationData> Execute(LoginInput input)
    {
        ArgumentNullException.ThrowIfNull(input);

        if (string.IsNullOrWhiteSpace(input.Email) || string.IsNullOrEmpty(input.Password))
            throw new InvalidCredentialsException();

        Optional<Account> found;
        try
        {
            found = await uow.Repo<IAccountRepository>().ByEmail(EmailAddress.Create(input.Email));
        }
        catch (DomainException)
        {
            throw new InvalidCredentialsException();
        }

        if (!found.HasValue)
        {
            // Spend the same time as a real check, so response times do not reveal which accounts exist.
            passwordHasher.Hash(input.Password);
            throw new InvalidCredentialsException();
        }

        Account account = found.Value;
        PasswordCheck check = passwordHasher.Verify(account.PasswordHash, input.Password);

        if (check == PasswordCheck.Failed)
            throw new InvalidCredentialsException();

        if (check == PasswordCheck.SuccessRehashNeeded)
        {
            account.ReplacePasswordHash(passwordHasher.Hash(input.Password));
            await uow.Save<IAccountRepository>(account);
            await uow.Do();
        }

        return account.ToAuthenticationData(tokenIssuer.Issue(account));
    }
}
