using FrituurApp.Payments.Domain.Entities;
using FrituurApp.Payments.Domain.Enums;
using FrituurApp.Payments.Domain.ValueObjects;
using FrituurApp.Payments.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace FrituurApp.Payments.Infrastructure.Tests;

[Collection(PostgreSqlPaymentsCollection.Name)]
public sealed class PaymentsPersistenceTests(PostgreSqlPaymentsFixture fixture)
{
    private static Payment CreateCreditPayment() => Payment.Create(
        Guid.NewGuid(), PaymentMethod.Credit, PaymentAmount.Create(23.45m),
        CardNumber.Create("4111111111111111"), Cvv.Create("123"), ExpiryDate.Create(12, 2099));

    [Fact]
    public async Task Repository_AddAndGet_PersistsPublicPaymentFields()
    {
        var payment = CreateCreditPayment();
        await using (var writeContext = fixture.CreateDbContext())
        {
            await new EfCorePaymentRepository(writeContext).AddAsync(payment);
        }

        await using var readContext = fixture.CreateDbContext();
        var result = await new EfCorePaymentRepository(readContext).GetByIdAsync(payment.Id);

        Assert.NotNull(result);
        Assert.Equal(payment.Id, result.Id);
        Assert.Equal(payment.OrderId, result.OrderId);
        Assert.Equal(PaymentMethod.Credit, result.Method);
        Assert.Equal(PaymentStatus.Pending, result.Status);
        Assert.Equal(23.45m, result.Amount.Value);
        // Card authorization data is intentionally ignored by the EF model and is not persisted.
        Assert.Null(result.CardNumber);
        Assert.Null(result.Cvv);
        Assert.Null(result.ExpiryDate);
    }

    [Fact]
    public async Task Repository_GetById_ReturnsNullForUnknownPayment()
    {
        await using var context = fixture.CreateDbContext();
        var result = await new EfCorePaymentRepository(context).GetByIdAsync(Guid.NewGuid());
        Assert.Null(result);
    }

    [Fact]
    public async Task Repository_Update_PersistsStatusChange()
    {
        var payment = Payment.Create(Guid.NewGuid(), PaymentMethod.BankTransfer, PaymentAmount.Create(7.50m));
        await using (var writeContext = fixture.CreateDbContext())
        {
            var repository = new EfCorePaymentRepository(writeContext);
            await repository.AddAsync(payment);
            payment.TransitionStatus(PaymentStatus.Failed);
            await repository.UpdateAsync(payment);
        }

        await using var readContext = fixture.CreateDbContext();
        var reloaded = await new EfCorePaymentRepository(readContext).GetByIdAsync(payment.Id);
        Assert.NotNull(reloaded);
        Assert.Equal(PaymentStatus.Failed, reloaded.Status);
    }

    [Fact]
    public void Model_UsesPaymentsSchemaAndExpectedColumns()
    {
        using var context = fixture.CreateDbContext();
        var entity = context.Model.FindEntityType(typeof(Payment));

        Assert.NotNull(entity);
        Assert.Equal("payments", entity.GetSchema());
        Assert.Equal("payments", entity.GetTableName());
        Assert.NotNull(entity.FindProperty(nameof(Payment.Id)));
        Assert.NotNull(entity.FindProperty(nameof(Payment.OrderId)));
        Assert.NotNull(entity.FindProperty(nameof(Payment.Method)));
        Assert.NotNull(entity.FindProperty(nameof(Payment.Status)));
        Assert.NotNull(entity.FindProperty(nameof(Payment.Amount)));
        Assert.Null(entity.FindProperty(nameof(Payment.CardNumber)));
        Assert.Null(entity.FindProperty(nameof(Payment.Cvv)));
        Assert.Null(entity.FindProperty(nameof(Payment.ExpiryDate)));
        Assert.Null(entity.FindProperty(nameof(Payment.DomainEvents)));
        Assert.Contains(entity.GetIndexes(), index => index.Properties.Any(property => property.Name == nameof(Payment.OrderId)));
    }
}
