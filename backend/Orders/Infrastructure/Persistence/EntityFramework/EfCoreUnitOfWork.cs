using Microsoft.Extensions.Logging;
using FrituurApp.Orders.Infrastructure.Persistence.EntityFramework.Configuration;
using FrituurApp.Shared.Infrastructure.Persistence.EntityFramework;

namespace FrituurApp.Orders.Infrastructure.Persistence.EntityFramework;

public sealed class EntityFrameworkUoW(OrderDomainDbContext dbContext, ILogger<EntityFrameworkUoW> logger) : BaseEntityFrameworkUoW<OrderDomainDbContext>(dbContext, logger)
{
}