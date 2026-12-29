using Microsoft.Extensions.Logging;
using FrituurApp.Shared.Infrastructure.Persistence.EntityFramework;
using FrituurApp.Payments.Infrastructure.Persistence.Configuration;
using FrituurApp.Payments.Application.Ports;

namespace FrituurApp.Orders.Infrastructure.Persistence.EntityFramework;

public sealed class EntityFrameworkUoW(PaymentsDomainDbContext dbContext, ILogger<EntityFrameworkUoW> logger) : BaseEntityFrameworkUoW<PaymentsDomainDbContext>(dbContext, logger), IPaymentUnitOfWork
{

}