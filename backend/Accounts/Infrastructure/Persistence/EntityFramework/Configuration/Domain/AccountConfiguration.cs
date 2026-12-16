using FrituurApp.Accounts.Domain.Accounts;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FrituurApp.Accounts.Infrastructure.Persistence.EntityFramework.Configuration.Domain;

public sealed class AccountConfiguration : IEntityTypeConfiguration<Account>
{
    public void Configure(EntityTypeBuilder<Account> builder)
    {
        builder.ToTable("accounts");

        builder.HasKey(account => account.Id);
        builder.Property(account => account.Id)
            .HasConversion(id => id.Value, value => new AccountId(value))
            .ValueGeneratedNever();

        builder.Property(account => account.Email)
            .HasConversion(email => email.Value, value => EmailAddress.Create(value))
            .HasMaxLength(EmailAddress.MaxLength)
            .IsRequired();
        builder.HasIndex(account => account.Email).IsUnique();

        builder.Property(account => account.DisplayName)
            .HasMaxLength(Account.DisplayNameMaxLength)
            .IsRequired();

        builder.Property(account => account.PasswordHash).IsRequired();

        builder.Property(account => account.Role)
            .HasConversion<string>()
            .HasMaxLength(20);

        builder.Ignore(account => account.DomainEvents);
    }
}
