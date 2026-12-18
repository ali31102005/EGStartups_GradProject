using EGStartups_Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace EGStartups_Persistence.Configurations;

public sealed class CategoryConfiguration : IEntityTypeConfiguration<Category>
{
    public void Configure(EntityTypeBuilder<Category> builder)
    {
        builder.ToTable("Categories");
        builder.HasKey(category => category.Id);

        builder.Property(category => category.Name)
            .IsRequired()
            .HasMaxLength(150);

        builder.Property(category => category.Slug)
            .IsRequired()
            .HasMaxLength(200);

        builder.HasIndex(category => category.Slug)
            .IsUnique();

        builder.Property(category => category.Description)
            .HasMaxLength(1000);

        builder.Property(category => category.IsActive)
            .HasDefaultValue(true);

        builder.HasIndex(category => category.ParentCategoryId);

        builder.HasOne(category => category.ParentCategory)
            .WithMany()
            .HasForeignKey(category => category.ParentCategoryId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
