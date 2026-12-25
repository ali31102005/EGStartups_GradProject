using EGStartups_Application.Common.Interfaces.Persistence;
using EGStartups_Application.Features.Products.Contracts;
using MediatR;

namespace EGStartups_Application.Features.Products.Queries.GetProducts;

public sealed class GetProductsQueryHandler(IProductRepository productRepository)
    : IRequestHandler<GetProductsQuery, GetProductsResponse>
{
    public async Task<GetProductsResponse> Handle(
        GetProductsQuery request,
        CancellationToken cancellationToken)
    {
        var (products, totalCount) = await productRepository.GetCatalogAsync(
            request.Search,
            request.CategoryId,
            request.StartupId,
            request.MinPrice,
            request.MaxPrice,
            request.SortBy,
            request.PageNumber,
            request.PageSize,
            cancellationToken);

        return new GetProductsResponse(
            products.Select(product => new ProductResponse(
                product.Id,
                product.Name,
                product.Description,
                product.Price,
                product.Stock,
                product.IsActive,
                product.ReleaseDate,
                product.CategoryId)).ToArray(),
            request.PageNumber,
            request.PageSize,
            totalCount);
    }
}
