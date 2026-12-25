using EGStartups_Application.Common.Interfaces.Persistence;
using EGStartups_Application.Features.Products.Contracts;
using MediatR;

namespace EGStartups_Application.Features.Products.Queries.GetProducts;

public sealed class GetProductDetailsQueryHandler(
    IProductRepository productRepository)
    : IRequestHandler<GetProductDetailsQuery, ProductDetailsResponse>
{
    public async Task<ProductDetailsResponse> Handle(
        GetProductDetailsQuery request,
        CancellationToken cancellationToken)
    {
        var product = await productRepository.GetActiveByIdWithImagesAsync(
            request.Id,
            cancellationToken);

        if (product is null)
        {
            throw new KeyNotFoundException("The product was not found.");
        }

        return new ProductDetailsResponse(
            product.Id,
            product.Name,
            product.Description,
            product.Price,
            product.Stock,
            product.IsActive,
            product.ReleaseDate,
            product.CategoryId,
            product.Images
                .OrderBy(image => image.Id)
                .Select(image => new ProductImageResponse(
                    image.Id,
                    image.ImageUrl,
                    image.AltText))
                .ToArray());
    }
}
