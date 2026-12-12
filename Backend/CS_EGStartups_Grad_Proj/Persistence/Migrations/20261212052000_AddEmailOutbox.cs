using EGStartups_Persistence.Data;
using EGStartups_Persistence.Outbox;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace EGStartups_Persistence.Migrations;

[DbContext(typeof(ApplicationDbContext))]
[Migration("20261212052000_AddEmailOutbox")]
public partial class AddEmailOutbox : Migration
{
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.CreateTable(
            name: "EmailOutboxMessages",
            columns: table => new
            {
                Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                Recipient = table.Column<string>(
                    type: "nvarchar(256)",
                    maxLength: 256,
                    nullable: false),
                ProtectedConfirmationLink = table.Column<string>(
                    type: "nvarchar(max)",
                    nullable: false),
                CreatedAt = table.Column<DateTimeOffset>(
                    type: "datetimeoffset",
                    nullable: false),
                NextAttemptAt = table.Column<DateTimeOffset>(
                    type: "datetimeoffset",
                    nullable: false),
                LockedUntil = table.Column<DateTimeOffset>(
                    type: "datetimeoffset",
                    nullable: true),
                SentAt = table.Column<DateTimeOffset>(
                    type: "datetimeoffset",
                    nullable: true),
                Attempts = table.Column<int>(type: "int", nullable: false),
                LastError = table.Column<string>(
                    type: "nvarchar(500)",
                    maxLength: 500,
                    nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_EmailOutboxMessages", message => message.Id);
            });

        migrationBuilder.CreateIndex(
            name: "IX_EmailOutboxMessages_SentAt_NextAttemptAt",
            table: "EmailOutboxMessages",
            columns: new[] { "SentAt", "NextAttemptAt" });
    }

    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropTable(name: "EmailOutboxMessages");
    }

    protected override void BuildTargetModel(ModelBuilder modelBuilder)
    {
        modelBuilder
            .HasAnnotation("ProductVersion", "9.0.23")
            .HasAnnotation("Relational:MaxIdentifierLength", 128);

        SqlServerModelBuilderExtensions.UseIdentityColumns(modelBuilder);

        modelBuilder.Entity<EmailOutboxMessage>(entity =>
        {
            entity.Property(message => message.Id)
                .HasColumnType("uniqueidentifier");
            entity.Property(message => message.Attempts)
                .HasColumnType("int");
            entity.Property(message => message.CreatedAt)
                .HasColumnType("datetimeoffset");
            entity.Property(message => message.LockedUntil)
                .HasColumnType("datetimeoffset");
            entity.Property(message => message.LastError)
                .HasMaxLength(500)
                .HasColumnType("nvarchar(500)");
            entity.Property(message => message.NextAttemptAt)
                .HasColumnType("datetimeoffset");
            entity.Property(message => message.ProtectedConfirmationLink)
                .IsRequired()
                .HasColumnType("nvarchar(max)");
            entity.Property(message => message.Recipient)
                .IsRequired()
                .HasMaxLength(256)
                .HasColumnType("nvarchar(256)");
            entity.Property(message => message.SentAt)
                .HasColumnType("datetimeoffset");

            entity.HasKey(message => message.Id);
            entity.HasIndex(message => new
            {
                message.SentAt,
                message.NextAttemptAt
            });
            entity.ToTable("EmailOutboxMessages");
        });
    }
}
