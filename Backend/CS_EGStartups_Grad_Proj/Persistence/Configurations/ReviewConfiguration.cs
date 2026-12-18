using EGStartups_Domain.Entities;
using EGStartups_Persistence.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace EGStartups_Persistence.Configurations;

public sealed class ReviewConfiguration : IEntityTypeConfiguration<Review>
{
    public void Configure(EntityTypeBuilder<Review> builder)
    {
        builder.ToTable("Review");
        builder.HasKey(review => review.Id);

        builder.Property(review => review.Text)
            .IsRequired()
            .HasMaxLength(4000);

        builder.HasIndex(review => review.ProductId);
        builder.HasIndex(review => review.UserId);

        builder.HasOne<Product>()
            .WithMany()
            .HasForeignKey(review => review.ProductId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne<ApplicationUser>()
            .WithMany()
            .HasForeignKey(review => review.UserId)
            .OnDelete(DeleteBehavior.NoAction);
    }
}
