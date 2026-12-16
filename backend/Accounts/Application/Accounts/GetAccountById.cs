using FrituurApp.Accounts.Application.Contracts.Data;
using FrituurApp.Accounts.Application.Contracts.Ports;
using FrituurApp.Accounts.Domain.Accounts;
using FrituurApp.Shared.Application.Contracts.Ports;
using FrituurApp.Shared.Exceptions;

namespace FrituurApp.Accounts.Application.Accounts;

public sealed class GetAccountById(
    IAccountsUnitOfWork uow
) : IUseCase<GetAccountByIdInput, AccountData>
{
    public async Task<AccountData> Execute(GetAccountByIdInput input)
    {
        Account account = (await uow.Repo<IAccountRepository>().ById(new AccountId(input.AccountId)))
            .OrElseThrow(() => new NotFoundException("The account was not found."));

        return account.ToData();
    }
}
