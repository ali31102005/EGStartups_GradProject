using EGStartups_Application.Common.Interfaces.Authentication;
using EGStartups_Application.Common.Interfaces.Persistence;
using EGStartups_Domain.Entities;
using MediatR;

namespace EGStartups_Application.Features.Products.Commands.CreateProduct;

public sealed class CreateProductCommandHandler(
    IProductRepository productRepository,
    IStartupRepository startupRepository,
    ICurrentUserService currentUserService)
    : IRequestHandler<CreateProductCommand, int>
{
    public async Task<int> Handle(
        CreateProductCommand request,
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

        var productName = request.Name.Trim();

        if (await productRepository.ExistsByStartupIdAndNameAsync(
                startup.Id,
                productName,
                cancellationToken))
        {
            throw new InvalidOperationException(
                "A product with this name already exists in your product list.");
        }

        if (!await productRepository.IsActiveCategoryAsync(
                request.CategoryId,
                cancellationToken))
        {
            throw new KeyNotFoundException("The selected category was not found.");
        }

        var product = new Product
        {
            StartupId = startup.Id,
            Name = productName,
            Description = request.Description?.Trim(),
            Price = request.Price,
            Stock = request.Stock,
            ReleaseDate = request.ReleaseDate,
            CategoryId = request.CategoryId,
            Images = request.Images?
                .Select(image => new ProductImage
                {
                    ImageUrl = image.ImageUrl.Trim(),
                    AltText = image.AltText?.Trim()
                })
                .ToList() ?? []
        };

        await productRepository.AddAsync(product, cancellationToken);
        await productRepository.SaveChangesAsync(cancellationToken);

        return product.Id;
    }
}
