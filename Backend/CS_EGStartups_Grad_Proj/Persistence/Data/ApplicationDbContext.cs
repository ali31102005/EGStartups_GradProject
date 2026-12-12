using EGStartups_Persistence.Identity;
using EGStartups_Persistence.Outbox;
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
        public DbSet<EmailOutboxMessage> EmailOutboxMessages =>
            Set<EmailOutboxMessage>();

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
        }





    }
}
