using EGStartups_Application.Common.Interfaces.Authentication;
using EGStartups_Application.Common.Interfaces.Persistence;
using MediatR;

namespace EGStartups_Application.Features.Products.Commands.UpdateProduct;

public sealed class UpdateProductCommandHandler(
    IProductRepository productRepository,
    IStartupRepository startupRepository,
    ICurrentUserService currentUserService)
    : IRequestHandler<UpdateProductCommand>
{
    public async Task Handle(
        UpdateProductCommand request,
        CancellationToken cancellationToken)
    {
        var startup = await startupRepository.GetByOwnerIdAsync(
            currentUserService.UserId,
            cancellationToken);

        if (startup is null)
        {
            throw new KeyNotFoundException("The product was not found.");
        }

        var product = await productRepository.GetByIdAndStartupIdTrackedAsync(
            request.Id,
            startup.Id,
            cancellationToken);

        if (product is null)
        {
            throw new KeyNotFoundException("The product was not found.");
        }

        if (!await productRepository.IsActiveCategoryAsync(
                request.CategoryId,
                cancellationToken))
        {
            throw new KeyNotFoundException("The selected category was not found.");
        }

        product.Name = request.Name.Trim();
        product.Description = request.Description?.Trim();
        product.Price = request.Price;
        product.Stock = request.Stock;
        product.ReleaseDate = request.ReleaseDate;
        product.CategoryId = request.CategoryId;

        await productRepository.SaveChangesAsync(cancellationToken);
    }
}
