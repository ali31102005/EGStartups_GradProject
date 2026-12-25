using EGStartups_Application.Common.Interfaces.Persistence;
using EGStartups_Application.Features.Products.Queries.GetProducts;
using EGStartups_Domain.Entities;
using EGStartups_Persistence.Data;
using Microsoft.EntityFrameworkCore;

namespace EGStartups_Persistence.Repositories;

public sealed class ProductRepository(ApplicationDbContext context)
    : IProductRepository
{
    public async Task<IReadOnlyCollection<Product>> GetByStartupIdAsync(
        Guid startupId,
        CancellationToken cancellationToken)
    {
        return await context.Products
            .AsNoTracking()
            .Where(product => product.StartupId == startupId)
            .OrderBy(product => product.Id)
            .ToListAsync(cancellationToken);
    }

    public Task<Product?> GetByIdAndStartupIdTrackedAsync(
        int productId,
        Guid startupId,
        CancellationToken cancellationToken)
    {
        return context.Products.FirstOrDefaultAsync(
            product => product.Id == productId
                && product.StartupId == startupId,
            cancellationToken);
    }

    public Task<Product?> GetByIdAndStartupIdWithImagesAsync(
        int productId,
        Guid startupId,
        CancellationToken cancellationToken)
    {
        return context.Products
            .AsNoTracking()
            .Include(product => product.Images)
            .FirstOrDefaultAsync(
                product => product.Id == productId
                    && product.StartupId == startupId,
                cancellationToken);
    }

    public Task<Product?> GetActiveByIdWithImagesAsync(
        int productId,
        CancellationToken cancellationToken)
    {
        return context.Products
            .AsNoTracking()
            .Include(product => product.Images)
            .FirstOrDefaultAsync(
                product => product.Id == productId && product.IsActive,
                cancellationToken);
    }

    public async Task<(IReadOnlyCollection<Product> Products, int TotalCount)>
        GetCatalogAsync(
            string? search,
            int? categoryId,
            Guid? startupId,
            decimal? minPrice,
            decimal? maxPrice,
            ProductSortBy sortBy,
            int pageNumber,
            int pageSize,
            CancellationToken cancellationToken)
    {
        var query = context.Products
            .AsNoTracking()
            .Where(product => product.IsActive);

        if (!string.IsNullOrWhiteSpace(search))
        {
            var searchTerm = search.Trim();
            query = query.Where(product => product.Name.Contains(searchTerm));
        }

        if (categoryId.HasValue)
        {
            query = query.Where(product => product.CategoryId == categoryId.Value);
        }

        if (startupId.HasValue)
        {
            query = query.Where(product => product.StartupId == startupId.Value);
        }

        if (minPrice.HasValue)
        {
            query = query.Where(product => product.Price >= minPrice.Value);
        }

        if (maxPrice.HasValue)
        {
            query = query.Where(product => product.Price <= maxPrice.Value);
        }

        var totalCount = await query.CountAsync(cancellationToken);

        query = sortBy switch
        {
            ProductSortBy.Price => query.OrderBy(product => product.Price)
                .ThenBy(product => product.Id),
            ProductSortBy.Popularity => query
                .OrderByDescending(product => product.AmountOfPurchases)
                .ThenByDescending(product => product.Id),
            _ => query.OrderByDescending(product => product.Id)
        };

        var products = await query
            .Skip((pageNumber - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync(cancellationToken);

        return (products, totalCount);
    }

    public Task<bool> ExistsByStartupIdAndNameAsync(
        Guid startupId,
        string name,
        CancellationToken cancellationToken)
    {
        var normalizedName = name.Trim().ToUpperInvariant();

        return context.Products.AnyAsync(
            product => product.StartupId == startupId
                && product.Name.Trim().ToUpper() == normalizedName,
            cancellationToken);
    }

    public Task<bool> IsActiveCategoryAsync(
        int categoryId,
        CancellationToken cancellationToken)
    {
        return context.Categories.AnyAsync(
            category => category.Id == categoryId && category.IsActive,
            cancellationToken);
    }

    public async Task AddAsync(
        Product product,
        CancellationToken cancellationToken)
    {
        await context.Products.AddAsync(product, cancellationToken);
    }

    public async Task RemoveAsync(
        Product product,
        CancellationToken cancellationToken)
    {
        var cartItems = await context.CartItems
            .Where(item => item.ProductId == product.Id)
            .ToListAsync(cancellationToken);

        context.CartItems.RemoveRange(cartItems);
        context.Products.Remove(product);
    }

    public Task SaveChangesAsync(CancellationToken cancellationToken)
    {
        return context.SaveChangesAsync(cancellationToken);
    }
}
