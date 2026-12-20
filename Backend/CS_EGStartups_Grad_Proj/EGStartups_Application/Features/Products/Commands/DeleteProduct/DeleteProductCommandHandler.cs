using EGStartups_Application.Common.Interfaces.Authentication;
using EGStartups_Application.Common.Interfaces.Persistence;
using MediatR;

namespace EGStartups_Application.Features.Products.Commands.DeleteProduct;

public sealed class DeleteProductCommandHandler(
    IProductRepository productRepository,
    IStartupRepository startupRepository,
    ICurrentUserService currentUserService)
    : IRequestHandler<DeleteProductCommand>
{
    public async Task Handle(
        DeleteProductCommand request,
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

        await productRepository.RemoveAsync(product, cancellationToken);
        await productRepository.SaveChangesAsync(cancellationToken);
    }
}
