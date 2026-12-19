using EGStartups_Application.Common.Interfaces.Persistence;
using EGStartups_Domain.Entities;
using EGStartups_Persistence.Data;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EGStartups_Persistence.Repositories
{
    public sealed class StartupRepository(ApplicationDbContext context)
    : IStartupRepository
    {
        public Task<bool> ExistsByOwnerIdAsync(
            Guid ownerUserId,
            CancellationToken cancellationToken)
        {
            return context.Startups.AnyAsync(
                startup => startup.OwnerUserId == ownerUserId,
                cancellationToken);
        }

        public Task<bool> SlugExistsAsync(
            string slug,
            CancellationToken cancellationToken)
        {
            return context.Startups.AnyAsync(
                startup => startup.Slug == slug,
                cancellationToken);
        }

        public async Task AddAsync(
            Startup startup,
            CancellationToken cancellationToken)
        {
            await context.Startups.AddAsync(startup, cancellationToken);
        }


        public Task<Startup?> GetByOwnerIdAsync(
            Guid ownerUserId,
            CancellationToken cancellationToken)
        {
            return context.Startups
                .AsNoTracking()
                .FirstOrDefaultAsync(
                    startup => startup.OwnerUserId == ownerUserId,
                    cancellationToken);
        }



        public Task<Startup?> GetTrackedByOwnerIdAsync(
            Guid ownerUserId,
            CancellationToken cancellationToken)
        {
            return context.Startups.FirstOrDefaultAsync(
                startup => startup.OwnerUserId == ownerUserId,
                cancellationToken);
        }


        public async Task<(IReadOnlyCollection<Startup> Startups, int TotalCount)>
        GetPagedAsync(
            int pageNumber,
            int pageSize,
            string? search,
            CancellationToken cancellationToken)
        {
            var query = context.Startups
                .AsNoTracking()
                .Where(startup => startup.Status == StartupStatus.Active);

            if (!string.IsNullOrWhiteSpace(search))
            {
                var searchTerm = search.Trim();

                query = query.Where(startup =>
                    startup.Name.Contains(searchTerm));
            }

            var totalCount = await query.CountAsync(cancellationToken);

            var startups = await query
                .OrderByDescending(startup => startup.CreatedAt)
                .ThenBy(startup => startup.Id)
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync(cancellationToken);

            return (startups, totalCount);
        }


        public Task SaveChangesAsync(CancellationToken cancellationToken)
        {
            return context.SaveChangesAsync(cancellationToken);
        }


    }
}
