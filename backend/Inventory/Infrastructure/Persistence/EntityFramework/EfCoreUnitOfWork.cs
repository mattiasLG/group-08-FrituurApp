using FrituurApp.Inventory.Application.Contracts.Ports;
using FrituurApp.Inventory.Domain.Items;
using FrituurApp.Inventory.Infrastructure.Persistence.EntityFramework.Configuration;
using FrituurApp.Shared.Infrastructure.Persistence.EntityFramework.Repositories;
namespace FrituurApp.Inventory.Infrastructure.Persistence.EntityFramework;

public sealed class EntityFrameworkUoW : EfCoreUnitOfWork<InventoryDomainDbContext>, IInventoryUnitOfWork
{
    public EntityFrameworkUoW(InventoryDomainDbContext context, IItemRepository repository) : base(context) =>
        Register(repository);
}
