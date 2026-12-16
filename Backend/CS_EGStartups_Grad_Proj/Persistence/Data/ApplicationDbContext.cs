using EGStartups_Persistence.Identity;
using EGStartups_Persistence.Outbox;
using EGStartups_Domain.Entities;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EGStartups_Persistence.Data
{
    public class ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
        : IdentityDbContext<ApplicationUser, IdentityRole<Guid>, Guid>(options)
    {


        public DbSet<RefreshToken> RefreshTokens => Set<RefreshToken>();
        public DbSet<EmailOutboxMessage> EmailOutboxMessages => Set<EmailOutboxMessage>();
        
        public DbSet<UserAddress> Addresses => Set<UserAddress>();
        
        public DbSet<Startup> Startups => Set<Startup>();
        
        
        public DbSet<Category> Categories => Set<Category>();
        
        public DbSet<Product> Products => Set<Product>();
        public DbSet<ProductVariant> ProductVariants => Set<ProductVariant>();
        public DbSet<ProductImage> ProductImages => Set<ProductImage>();
        public DbSet<BrandSocialLink> BrandSocialLinks => Set<BrandSocialLink>();
        
        public DbSet<Review> Reviews => Set<Review>();
        public DbSet<Wishlist> Wishlists => Set<Wishlist>();
        public DbSet<Cart> Carts => Set<Cart>();
        public DbSet<CartItem> CartItems => Set<CartItem>();
        

        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);

            builder.Entity<RefreshToken>(entity =>
            {
                entity.HasKey(x => x.Id);

                entity.Property(x => x.TokenHash)
                    .IsRequired()
                    .HasMaxLength(64);

                entity.HasIndex(x => x.TokenHash)
                    .IsUnique();

                entity.HasOne(x => x.User)
                    .WithMany()
                    .HasForeignKey(x => x.UserId)
                    .OnDelete(DeleteBehavior.Cascade);
            });

            builder.Entity<EmailOutboxMessage>(entity =>
            {
                entity.HasKey(message => message.Id);

                entity.Property(message => message.Recipient)
                    .IsRequired()
                    .HasMaxLength(256);

                entity.Property(message => message.ProtectedConfirmationLink)
                    .IsRequired();

                entity.Property(message => message.LastError)
                    .HasMaxLength(500);

                entity.HasIndex(message => new
                {
                    message.SentAt,
                    message.NextAttemptAt
                });
            });

            builder.Entity<Startup>(entity =>
            {
                entity.HasKey(startup => startup.Id);

                entity.Property(startup => startup.Name)
                    .IsRequired()
                    .HasMaxLength(150);

                entity.Property(startup => startup.Location)
                    .HasMaxLength(300);

                entity.Property(startup => startup.Phone)
                    .HasMaxLength(32);

                entity.Property(startup => startup.Email)
                    .HasMaxLength(256);

                entity.Property(startup => startup.Slug)
                    .IsRequired()
                    .HasMaxLength(200);

                entity.HasIndex(startup => startup.Slug)
                    .IsUnique();

                entity.HasIndex(startup => startup.OwnerUserId)
                    .IsUnique();

                entity.Property(startup => startup.CoverUrl)
                    .HasMaxLength(2048);

                entity.Property(startup => startup.LogoUrl)
                    .HasMaxLength(2048);

                entity.Property(startup => startup.Description);

                entity.Property(startup => startup.Status)
                    .HasConversion<string>()
                    .HasMaxLength(32)
                    .HasDefaultValue(StartupStatus.Pending)
                    .HasSentinel(StartupStatus.Pending);

                entity.HasOne<ApplicationUser>()
                    .WithMany()
                    .HasForeignKey(startup => startup.OwnerUserId)
                    .OnDelete(DeleteBehavior.Cascade);
            });

            builder.Entity<UserAddress>(entity =>
            {
                entity.ToTable("Addresses");
                entity.HasKey(address => address.Id);

                entity.Property(address => address.Country)
                    .IsRequired()
                    .HasMaxLength(100);

                entity.Property(address => address.Governorate)
                    .IsRequired()
                    .HasMaxLength(100);

                entity.Property(address => address.City)
                    .IsRequired()
                    .HasMaxLength(100);

                entity.HasIndex(address => address.UserId);

                entity.HasOne<ApplicationUser>()
                    .WithMany()
                    .HasForeignKey(address => address.UserId)
                    .OnDelete(DeleteBehavior.Cascade);
            });

            builder.Entity<Product>(entity =>
            {
                entity.ToTable("Products", table =>
                    table.HasCheckConstraint(
                        "CK_Products_Stock_NonNegative",
                        "[Stock] >= 0"));

                entity.HasKey(product => product.Id);

                entity.Property(product => product.Name)
                    .IsRequired()
                    .HasMaxLength(150);

                entity.Property(product => product.Description)
                    .HasMaxLength(2000);

                entity.Property(product => product.Price)
                    .HasPrecision(18, 2);

                entity.Property(product => product.Stock)
                    .HasDefaultValue(0);

                entity.Property(product => product.AmountOfPurchases)
                    .HasDefaultValue(0);

                entity.Property(product => product.ReleaseDate)
                    .HasColumnType("date");

                entity.Property(product => product.IsActive)
                    .HasComputedColumnSql(
                        "CASE WHEN [Stock] > 0 THEN CONVERT(bit, 1) ELSE CONVERT(bit, 0) END",
                        stored: true);

                entity.HasIndex(product => product.StartupId);
                entity.HasIndex(product => product.CategoryId);

                entity.HasOne<Startup>()
                    .WithMany()
                    .HasForeignKey(product => product.StartupId)
                    .OnDelete(DeleteBehavior.Cascade);

                entity.HasOne(product => product.Category)
                    .WithMany(category => category.Products)
                    .HasForeignKey(product => product.CategoryId)
                    .OnDelete(DeleteBehavior.Restrict);
            });

            builder.Entity<Review>(entity =>
            {
                entity.ToTable("Review");
                entity.HasKey(review => review.Id);

                entity.Property(review => review.Text)
                    .IsRequired()
                    .HasMaxLength(4000);

                entity.HasIndex(review => review.ProductId);
                entity.HasIndex(review => review.UserId);

                entity.HasOne<Product>()
                    .WithMany()
                    .HasForeignKey(review => review.ProductId)
                    .OnDelete(DeleteBehavior.Cascade);

                entity.HasOne<ApplicationUser>()
                    .WithMany()
                    .HasForeignKey(review => review.UserId)
                    .OnDelete(DeleteBehavior.NoAction);
            });

            builder.Entity<ProductImage>(entity =>
            {
                entity.ToTable("ProductImage");
                entity.HasKey(image => image.Id);

                entity.Property(image => image.ImageUrl)
                    .IsRequired()
                    .HasMaxLength(2048);

                entity.Property(image => image.AltText)
                    .HasMaxLength(500);

                entity.HasIndex(image => image.ProductId);

                entity.HasOne<Product>()
                    .WithMany()
                    .HasForeignKey(image => image.ProductId)
                    .OnDelete(DeleteBehavior.Cascade);
            });

            builder.Entity<ProductVariant>(entity =>
            {
                entity.ToTable("ProductVariants", table =>
                {
                    table.HasCheckConstraint(
                        "CK_ProductVariants_Stock_NonNegative",
                        "[Stock] >= 0");
                    table.HasCheckConstraint(
                        "CK_ProductVariants_PriceOverride_NonNegative",
                        "[PriceOverride] IS NULL OR [PriceOverride] >= 0");
                });

                entity.HasKey(variant => variant.Id);

                entity.Property(variant => variant.Sku)
                    .IsRequired()
                    .HasMaxLength(100);

                entity.HasIndex(variant => variant.Sku)
                    .IsUnique();

                entity.Property(variant => variant.VariantName)
                    .IsRequired()
                    .HasMaxLength(150);

                entity.Property(variant => variant.Attributes)
                    .IsRequired()
                    .HasColumnType("nvarchar(max)")
                    .HasDefaultValue("{}");

                entity.Property(variant => variant.Stock)
                    .HasDefaultValue(0);

                entity.Property(variant => variant.PriceOverride)
                    .HasPrecision(18, 2);

                entity.HasIndex(variant => variant.ProductId);

                entity.HasOne<Product>()
                    .WithMany(product => product.Variants)
                    .HasForeignKey(variant => variant.ProductId)
                    .OnDelete(DeleteBehavior.Cascade);
            });

            builder.Entity<Wishlist>(entity =>
            {
                entity.ToTable("Wishlists");
                entity.HasKey(item => item.Id);

                entity.HasIndex(item => new { item.UserId, item.ProductId })
                    .IsUnique();

                entity.HasOne<ApplicationUser>()
                    .WithMany()
                    .HasForeignKey(item => item.UserId)
                    .OnDelete(DeleteBehavior.NoAction);

                entity.HasOne<Product>()
                    .WithMany()
                    .HasForeignKey(item => item.ProductId)
                    .OnDelete(DeleteBehavior.Cascade);
            });

            builder.Entity<Cart>(entity =>
            {
                entity.ToTable("Carts");
                entity.HasKey(cart => cart.Id);

                entity.HasIndex(cart => cart.UserId)
                    .IsUnique();

                entity.HasOne<ApplicationUser>()
                    .WithMany()
                    .HasForeignKey(cart => cart.UserId)
                    .OnDelete(DeleteBehavior.Cascade);
            });

            builder.Entity<CartItem>(entity =>
            {
                entity.ToTable("CartItems", table =>
                    table.HasCheckConstraint(
                        "CK_CartItems_Quantity_Positive",
                        "[Quantity] > 0"));

                entity.HasKey(item => item.Id);

                entity.Property(item => item.Quantity)
                    .IsRequired();

                entity.HasIndex(item => new { item.CartId, item.ProductId })
                    .IsUnique();

                entity.HasOne<Cart>()
                    .WithMany(cart => cart.Items)
                    .HasForeignKey(item => item.CartId)
                    .OnDelete(DeleteBehavior.Cascade);

                entity.HasOne<Product>()
                    .WithMany()
                    .HasForeignKey(item => item.ProductId)
                    .OnDelete(DeleteBehavior.NoAction);
            });

            builder.Entity<Category>(entity =>
            {
                entity.ToTable("Categories");
                entity.HasKey(category => category.Id);

                entity.Property(category => category.Name)
                    .IsRequired()
                    .HasMaxLength(150);

                entity.Property(category => category.Slug)
                    .IsRequired()
                    .HasMaxLength(200);

                entity.HasIndex(category => category.Slug)
                    .IsUnique();

                entity.Property(category => category.Description)
                    .HasMaxLength(1000);

                entity.Property(category => category.IsActive)
                    .HasDefaultValue(true);

                entity.HasIndex(category => category.ParentCategoryId);

                entity.HasOne(category => category.ParentCategory)
                    .WithMany()
                    .HasForeignKey(category => category.ParentCategoryId)
                    .OnDelete(DeleteBehavior.Restrict);
            });

            builder.Entity<BrandSocialLink>(entity =>
            {
                entity.ToTable("BrandSocialLinks");
                entity.HasKey(link => link.Id);

                entity.Property(link => link.Platform)
                    .IsRequired()
                    .HasMaxLength(50);

                entity.Property(link => link.Url)
                    .IsRequired()
                    .HasMaxLength(2048);

                entity.HasIndex(link => link.StartupId);

                entity.HasOne<Startup>()
                    .WithMany()
                    .HasForeignKey(link => link.StartupId)
                    .OnDelete(DeleteBehavior.Cascade);
            });
        }





    }
}
