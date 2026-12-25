using MediatR;
using EGStartups_Application.Features.Products.Contracts;

namespace EGStartups_Application.Features.Products.Commands.CreateProduct;

public sealed record CreateProductCommand(
    string Name,
    string? Description,
    decimal Price,
    int Stock,
    DateOnly? ReleaseDate,
    int CategoryId,
    IReadOnlyCollection<CreateProductImageRequest>? Images = null) : IRequest<int>;
