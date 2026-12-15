using FrituurApp.Tickets.Domain.Tickets;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FrituurApp.Tickets.Infrastructure.Persistence.EntityFramework.Configuration.Domain;

public sealed class TicketConfiguration : IEntityTypeConfiguration<Ticket>
{
    public void Configure(EntityTypeBuilder<Ticket> builder)
    {
        builder.ToTable("tickets");

        builder.HasKey(ticket => ticket.Id);
        builder.Property(ticket => ticket.Id)
            .HasConversion(id => id.Value, value => new TicketId(value))
            .ValueGeneratedNever();

        builder.HasIndex(ticket => ticket.OrderId).IsUnique();
        builder.HasIndex(ticket => ticket.Status);

        builder.Property(ticket => ticket.Status)
            .HasConversion<string>()
            .HasMaxLength(20);

        builder.Property(ticket => ticket.Version).IsConcurrencyToken();

        builder.Ignore(ticket => ticket.DomainEvents);

        builder.OwnsMany(ticket => ticket.Items, item =>
        {
            item.ToTable("ticket_items");
            item.WithOwner().HasForeignKey("TicketId");
            item.HasKey("TicketId", nameof(TicketItem.LineNumber));

            item.Property(i => i.LineNumber).ValueGeneratedNever();
            item.Property(i => i.NameNl).HasMaxLength(200).IsRequired();
            item.Property(i => i.NameEn).HasMaxLength(200).IsRequired();
            item.Property(i => i.Portion).HasMaxLength(20);
            item.Property(i => i.Note).HasMaxLength(500);

            item.Ignore(i => i.Extras);
            item.Ignore(i => i.Without);
            item.Property<string[]>("_extras").HasColumnName(nameof(TicketItem.Extras)).IsRequired();
            item.Property<string[]>("_without").HasColumnName(nameof(TicketItem.Without)).IsRequired();
        });

        builder.Navigation(ticket => ticket.Items)
            .UsePropertyAccessMode(PropertyAccessMode.Field);
    }
}
