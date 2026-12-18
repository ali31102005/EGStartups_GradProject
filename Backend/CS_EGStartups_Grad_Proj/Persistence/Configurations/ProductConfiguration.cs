using EGStartups_Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace EGStartups_Persistence.Configurations;

public sealed class ProductConfiguration : IEntityTypeConfiguration<Product>
{
    public void Configure(EntityTypeBuilder<Product> builder)
    {
        builder.ToTable("Products", table =>
            table.HasCheckConstraint(
                "CK_Products_Stock_NonNegative",
                "[Stock] >= 0"));

        builder.HasKey(product => product.Id);

        builder.Property(product => product.Name)
            .IsRequired()
            .HasMaxLength(150);

        builder.Property(product => product.Description)
            .HasMaxLength(2000);

        builder.Property(product => product.Price)
            .HasPrecision(18, 2);

        builder.Property(product => product.Stock)
            .HasDefaultValue(0);

        builder.Property(product => product.AmountOfPurchases)
            .HasDefaultValue(0);

        builder.Property(product => product.ReleaseDate)
            .HasColumnType("date");

        // Persisted so availability can be filtered without evaluating stock at query time.
        builder.Property(product => product.IsActive)
            .HasComputedColumnSql(
                "CASE WHEN [Stock] > 0 THEN CONVERT(bit, 1) ELSE CONVERT(bit, 0) END",
                stored: true);

        builder.HasIndex(product => product.StartupId);
        builder.HasIndex(product => product.CategoryId);

        builder.HasOne<Startup>()
            .WithMany()
            .HasForeignKey(product => product.StartupId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne(product => product.Category)
            .WithMany(category => category.Products)
            .HasForeignKey(product => product.CategoryId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
