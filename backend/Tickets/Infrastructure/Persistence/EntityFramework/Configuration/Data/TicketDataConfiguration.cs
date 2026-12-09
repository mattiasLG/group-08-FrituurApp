using FrituurApp.Tickets.Application.Contracts.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FrituurApp.Tickets.Infrastructure.Persistence.EntityFramework.Configuration.Data;

/// <summary>Maps the read model onto "tickets" and "ticket_items". Column names must match the migrations.</summary>
public sealed class TicketDataConfiguration : IEntityTypeConfiguration<TicketData>
{
    public void Configure(EntityTypeBuilder<TicketData> builder)
    {
        builder.ToTable("tickets");
        builder.HasKey(ticket => ticket.Id);

        builder.Property(ticket => ticket.Status).HasMaxLength(20);

        builder.OwnsMany(ticket => ticket.Items, item =>
        {
            item.ToTable("ticket_items");
            item.WithOwner().HasForeignKey("TicketId");
            item.HasKey("TicketId", nameof(TicketItemData.LineNumber));

            item.Property(value => value.LineNumber).ValueGeneratedNever();
            item.Property(value => value.Portion).HasMaxLength(20);
            item.Property(value => value.Note).HasMaxLength(500);
            item.Property(value => value.Extras).HasColumnName("Extras");
            item.Property(value => value.Without).HasColumnName("Without");

            item.OwnsOne(value => value.Name, name =>
            {
                name.Property(text => text.Nl).HasColumnName("NameNl").HasMaxLength(200);
                name.Property(text => text.En).HasColumnName("NameEn").HasMaxLength(200);
            });
            item.Navigation(value => value.Name).IsRequired();
        });
    }
}
