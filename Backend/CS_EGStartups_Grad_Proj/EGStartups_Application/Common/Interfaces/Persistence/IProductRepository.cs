using EGStartups_Domain.Entities;

namespace EGStartups_Application.Common.Interfaces.Persistence;

public interface IProductRepository
{
    Task<IReadOnlyCollection<Product>> GetByStartupIdAsync(
        Guid startupId,
        CancellationToken cancellationToken);

    Task<Product?> GetByIdAndStartupIdTrackedAsync(
        int productId,
        Guid startupId,
        CancellationToken cancellationToken);

    Task<bool> ExistsByStartupIdAndNameAsync(
        Guid startupId,
        string name,
        CancellationToken cancellationToken);

    Task<bool> IsActiveCategoryAsync(
        int categoryId,
        CancellationToken cancellationToken);

    Task AddAsync(Product product, CancellationToken cancellationToken);

    Task RemoveAsync(Product product, CancellationToken cancellationToken);

    Task SaveChangesAsync(CancellationToken cancellationToken);
}
