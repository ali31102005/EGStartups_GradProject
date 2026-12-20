using MediatR;

namespace EGStartups_Application.Features.Products.Commands.UpdateProduct;

public sealed record UpdateProductCommand(
    int Id,
    string Name,
    string? Description,
    decimal Price,
    int Stock,
    DateOnly? ReleaseDate,
    int CategoryId) : IRequest;
