using FrituurApp.Inventory.Application.Contracts.Ports;

namespace FrituurApp.Accounts.Application.Contracts.Ports;

/// <summary>Own port so it does not clash with the IUnitOfWork of the Inventory module.</summary>
public interface IAccountsUnitOfWork : IUnitOfWork
{
}
