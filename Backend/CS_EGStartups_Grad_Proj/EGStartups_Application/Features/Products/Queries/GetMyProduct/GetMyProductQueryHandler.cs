using EGStartups_Application.Common.Interfaces.Authentication;
using EGStartups_Application.Common.Interfaces.Persistence;
using EGStartups_Application.Features.Products.Contracts;
using MediatR;

namespace EGStartups_Application.Features.Products.Queries.GetMyProduct;

public sealed class GetMyProductQueryHandler(
    IProductRepository productRepository,
    IStartupRepository startupRepository,
    ICurrentUserService currentUserService)
    : IRequestHandler<GetMyProductQuery, ProductDetailsResponse>
{
    public async Task<ProductDetailsResponse> Handle(
        GetMyProductQuery request,
        CancellationToken cancellationToken)
    {
        var startup = await startupRepository.GetByOwnerIdAsync(
            currentUserService.UserId,
            cancellationToken);

        if (startup is null)
        {
            throw new KeyNotFoundException("The product was not found.");
        }

        var product = await productRepository.GetByIdAndStartupIdWithImagesAsync(
            request.Id,
            startup.Id,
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
