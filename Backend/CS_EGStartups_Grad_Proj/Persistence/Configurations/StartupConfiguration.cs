using EGStartups_Domain.Entities;
using EGStartups_Persistence.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace EGStartups_Persistence.Configurations;

public sealed class StartupConfiguration : IEntityTypeConfiguration<Startup>
{
    public void Configure(EntityTypeBuilder<Startup> builder)
    {
        builder.HasKey(startup => startup.Id);

        builder.Property(startup => startup.Name)
            .IsRequired()
            .HasMaxLength(150);

        builder.Property(startup => startup.Location)
            .HasMaxLength(300);

        builder.Property(startup => startup.Phone)
            .HasMaxLength(32);

        builder.Property(startup => startup.Email)
            .HasMaxLength(256);

        builder.Property(startup => startup.Slug)
            .IsRequired()
            .HasMaxLength(200);

        builder.HasIndex(startup => startup.Slug)
            .IsUnique();

        builder.HasIndex(startup => startup.OwnerUserId)
            .IsUnique();

        builder.Property(startup => startup.CoverUrl)
            .HasMaxLength(2048);

        builder.Property(startup => startup.LogoUrl)
            .HasMaxLength(2048);

        builder.Property(startup => startup.Description);

        // Sentinel matches the CLR default so Pending is still written as the column default.
        builder.Property(startup => startup.Status)
            .HasConversion<string>()
            .HasMaxLength(32)
            .HasDefaultValue(StartupStatus.Pending)
            .HasSentinel(StartupStatus.Pending);

        builder.HasOne<ApplicationUser>()
            .WithMany()
            .HasForeignKey(startup => startup.OwnerUserId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
