using EGStartups_Application.Common.Interfaces.Authentication;
using EGStartups_Application.Common.Interfaces.Persistence;
using EGStartups_Application.Features.Products.Contracts;
using MediatR;

namespace EGStartups_Application.Features.Products.Queries.GetMyProducts;

public sealed class GetMyProductsQueryHandler(
    IProductRepository productRepository,
    IStartupRepository startupRepository,
    ICurrentUserService currentUserService)
    : IRequestHandler<GetMyProductsQuery, IReadOnlyCollection<ProductResponse>>
{
    public async Task<IReadOnlyCollection<ProductResponse>> Handle(
        GetMyProductsQuery request,
        CancellationToken cancellationToken)
    {
        var startup = await startupRepository.GetByOwnerIdAsync(
            currentUserService.UserId,
            cancellationToken);

        if (startup is null)
        {
            throw new KeyNotFoundException(
                "You haven't created a Dokana yet.");
        }

        var products = await productRepository.GetByStartupIdAsync(
            startup.Id,
            cancellationToken);

        return products.Select(product => new ProductResponse(
            product.Id,
            product.Name,
            product.Description,
            product.Price,
            product.Stock,
            product.IsActive,
            product.ReleaseDate,
            product.CategoryId)).ToArray();
    }
}
