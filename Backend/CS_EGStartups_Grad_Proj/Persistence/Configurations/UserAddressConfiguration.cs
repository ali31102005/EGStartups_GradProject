using EGStartups_Domain.Entities;
using EGStartups_Persistence.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace EGStartups_Persistence.Configurations;

public sealed class UserAddressConfiguration : IEntityTypeConfiguration<UserAddress>
{
    public void Configure(EntityTypeBuilder<UserAddress> builder)
    {
        builder.ToTable("Addresses");
        builder.HasKey(address => address.Id);

        builder.Property(address => address.Country)
            .IsRequired()
            .HasMaxLength(100);

        builder.Property(address => address.Governorate)
            .IsRequired()
            .HasMaxLength(100);

        builder.Property(address => address.City)
            .IsRequired()
            .HasMaxLength(100);

        builder.HasIndex(address => address.UserId);

        builder.HasOne<ApplicationUser>()
            .WithMany()
            .HasForeignKey(address => address.UserId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
