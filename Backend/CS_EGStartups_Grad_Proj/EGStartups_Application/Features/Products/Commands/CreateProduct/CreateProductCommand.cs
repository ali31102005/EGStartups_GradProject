using MediatR;

namespace EGStartups_Application.Features.Products.Commands.CreateProduct;

public sealed record CreateProductCommand(
    string Name,
    string? Description,
    decimal Price,
    int Stock,
    DateOnly? ReleaseDate,
    int CategoryId) : IRequest<int>;
