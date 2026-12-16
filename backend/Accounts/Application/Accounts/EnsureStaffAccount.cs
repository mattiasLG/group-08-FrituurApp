using FrituurApp.Accounts.Application.Contracts.Data;
using FrituurApp.Accounts.Application.Contracts.Ports;
using FrituurApp.Accounts.Domain.Accounts;
using FrituurApp.Shared.Application.Contracts.Ports;

namespace FrituurApp.Accounts.Application.Accounts;

/// <summary>Creates a staff account (Admin or Kitchen) if it does not exist yet. Used by the seeder.</summary>
public sealed class EnsureStaffAccount(
    IAccountsUnitOfWork uow,
    IPasswordHasher passwordHasher,
    TimeProvider timeProvider
) : IUseCase<EnsureStaffAccountInput, AccountData>
{
    public async Task<AccountData> Execute(EnsureStaffAccountInput input)
    {
        ArgumentNullException.ThrowIfNull(input);

        if (!Enum.TryParse(input.Role, ignoreCase: true, out Role role) || role == Role.Customer || !Enum.IsDefined(role))
            throw new ArgumentException($"'{input.Role}' is not a staff role. Use Admin or Kitchen.", nameof(input));

        EmailAddress email = EmailAddress.Create(input.Email);
        IAccountRepository repo = uow.Repo<IAccountRepository>();

        var existing = await repo.ByEmail(email);
        if (existing.HasValue)
            return existing.Value.ToData();

        PasswordPolicy.Ensure(input.Password);

        Account account = Account.Register(
            email,
            input.DisplayName,
            passwordHasher.Hash(input.Password),
            role,
            timeProvider.GetUtcNow().UtcDateTime
        );

        await uow.Save<IAccountRepository>(account);
        await uow.Do();

        return account.ToData();
    }
}
