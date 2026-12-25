using EGStartups_Domain.Entities;
using EGStartups_Application.Features.Products.Queries.GetProducts;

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

    Task<Product?> GetByIdAndStartupIdWithImagesAsync(
        int productId,
        Guid startupId,
        CancellationToken cancellationToken);

    Task<Product?> GetActiveByIdWithImagesAsync(
        int productId,
        CancellationToken cancellationToken);

    Task<(IReadOnlyCollection<Product> Products, int TotalCount)> GetCatalogAsync(
        string? search,
        int? categoryId,
        Guid? startupId,
        decimal? minPrice,
        decimal? maxPrice,
        ProductSortBy sortBy,
        int pageNumber,
        int pageSize,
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
