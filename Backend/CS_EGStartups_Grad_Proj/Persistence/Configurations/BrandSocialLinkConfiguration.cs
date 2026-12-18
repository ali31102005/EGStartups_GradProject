using EGStartups_Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace EGStartups_Persistence.Configurations;

public sealed class BrandSocialLinkConfiguration : IEntityTypeConfiguration<BrandSocialLink>
{
    public void Configure(EntityTypeBuilder<BrandSocialLink> builder)
    {
        builder.ToTable("BrandSocialLinks");
        builder.HasKey(link => link.Id);

        builder.Property(link => link.Platform)
            .IsRequired()
            .HasMaxLength(50);

        builder.Property(link => link.Url)
            .IsRequired()
            .HasMaxLength(2048);

        builder.HasIndex(link => link.StartupId);

        builder.HasOne<Startup>()
            .WithMany()
            .HasForeignKey(link => link.StartupId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
