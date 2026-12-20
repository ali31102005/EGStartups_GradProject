using EGStartups_Application.Common.Interfaces.Persistence;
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
