using EGStartups_Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EGStartups_Application.Common.Interfaces.Persistence
{
    public interface IStartupRepository
    {
        Task<bool> ExistsByOwnerIdAsync(
            Guid ownerUserId,
            CancellationToken cancellationToken);

        Task<bool> SlugExistsAsync(
            string slug,
            CancellationToken cancellationToken);

        Task AddAsync(
            Startup startup,
            CancellationToken cancellationToken);

        Task SaveChangesAsync(
            CancellationToken cancellationToken);

        Task<Startup?> GetByOwnerIdAsync(
            Guid ownerUserId,
            CancellationToken cancellationToken);

        Task<Startup?> GetTrackedByOwnerIdAsync(
        Guid ownerUserId,
        CancellationToken cancellationToken);

        Task<(IReadOnlyCollection<Startup> Startups, int TotalCount)> GetPagedAsync(
            int pageNumber,
            int pageSize,
            string? search,
            CancellationToken cancellationToken);
    }
}
