using EGStartups_Application.Common.Interfaces.Authentication;
using EGStartups_Application.Common.Interfaces.Persistence;
using MediatR;

namespace EGStartups_Application.Features.Products.Commands.SetProductStatus;

public sealed class SetProductStatusCommandHandler(
    IProductRepository productRepository,
    IStartupRepository startupRepository,
    ICurrentUserService currentUserService)
    : IRequestHandler<SetProductStatusCommand>
{
    public async Task Handle(
        SetProductStatusCommand request,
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

        product.SetActive(request.IsActive);
        await productRepository.SaveChangesAsync(cancellationToken);
    }
}
