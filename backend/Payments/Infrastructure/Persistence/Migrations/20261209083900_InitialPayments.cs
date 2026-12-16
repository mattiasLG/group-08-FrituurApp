using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;
using Microsoft.EntityFrameworkCore;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;
using FrituurApp.Payments.Infrastructure.Persistence.Configuration;
using FrituurApp.Payments.Infrastructure.Persistence.Configuration.Vendors;

namespace FrituurApp.Payments.Infrastructure.Persistence.Migrations;

[DbContext(typeof(PostgresDomainDbContext))]
[Migration("20261209083900_InitialPayments")]
public partial class InitialPayments : Migration
{
    protected override void BuildTargetModel(ModelBuilder modelBuilder)
    {
        modelBuilder
            .HasDefaultSchema(PaymentsDomainDbContext.Schema)
            .HasAnnotation("ProductVersion", "10.0.7")
            .HasAnnotation("Relational:MaxIdentifierLength", 63);

        NpgsqlModelBuilderExtensions.UseIdentityByDefaultColumns(modelBuilder);

        modelBuilder.Entity("FrituurApp.Payments.Domain.Entities.Payment", entity =>
        {
            entity.Property<Guid>("Id")
                .ValueGeneratedOnAdd()
                .HasColumnType("uuid");

            entity.Property<decimal>("Amount")
                .HasPrecision(10, 2)
                .HasColumnType("numeric(10,2)");

            entity.Property<string>("Method")
                .IsRequired()
                .HasMaxLength(30)
                .HasColumnType("character varying(30)");

            entity.Property<Guid>("OrderId")
                .HasColumnType("uuid");

            entity.Property<string>("Status")
                .IsRequired()
                .HasMaxLength(30)
                .HasColumnType("character varying(30)");

            entity.HasKey("Id");
            entity.HasIndex("OrderId");
            entity.ToTable("payments", PaymentsDomainDbContext.Schema);
        });
    }

    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.EnsureSchema(name: PaymentsDomainDbContext.Schema);

        migrationBuilder.CreateTable(
            name: "payments",
            schema: PaymentsDomainDbContext.Schema,
            columns: table => new
            {
                Id = table.Column<Guid>(type: "uuid", nullable: false),
                OrderId = table.Column<Guid>(type: "uuid", nullable: false),
                Method = table.Column<string>(
                    type: "character varying(30)",
                    maxLength: 30,
                    nullable: false),
                Status = table.Column<string>(
                    type: "character varying(30)",
                    maxLength: 30,
                    nullable: false),
                Amount = table.Column<decimal>(
                    type: "numeric(10,2)",
                    precision: 10,
                    scale: 2,
                    nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_payments", payment => payment.Id);
            });

        migrationBuilder.CreateIndex(
            name: "IX_payments_OrderId",
            schema: PaymentsDomainDbContext.Schema,
            table: "payments",
            column: "OrderId");
    }

    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropTable(
            name: "payments",
            schema: PaymentsDomainDbContext.Schema);
    }
}
