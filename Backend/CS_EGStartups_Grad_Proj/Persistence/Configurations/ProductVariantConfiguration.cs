using EGStartups_Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace EGStartups_Persistence.Configurations;

public sealed class ProductVariantConfiguration : IEntityTypeConfiguration<ProductVariant>
{
    public void Configure(EntityTypeBuilder<ProductVariant> builder)
    {
        builder.ToTable("ProductVariants", table =>
        {
            table.HasCheckConstraint(
                "CK_ProductVariants_Stock_NonNegative",
                "[Stock] >= 0");
            table.HasCheckConstraint(
                "CK_ProductVariants_PriceOverride_NonNegative",
                "[PriceOverride] IS NULL OR [PriceOverride] >= 0");
        });

        builder.HasKey(variant => variant.Id);

        builder.Property(variant => variant.Sku)
            .IsRequired()
            .HasMaxLength(100);

        builder.HasIndex(variant => variant.Sku)
            .IsUnique();

        builder.Property(variant => variant.VariantName)
            .IsRequired()
            .HasMaxLength(150);

        builder.Property(variant => variant.Attributes)
            .IsRequired()
            .HasColumnType("nvarchar(max)")
            .HasDefaultValue("{}");

        builder.Property(variant => variant.Stock)
            .HasDefaultValue(0);

        builder.Property(variant => variant.PriceOverride)
            .HasPrecision(18, 2);

        builder.HasIndex(variant => variant.ProductId);

        builder.HasOne<Product>()
            .WithMany(product => product.Variants)
            .HasForeignKey(variant => variant.ProductId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
