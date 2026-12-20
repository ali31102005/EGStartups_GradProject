namespace EGStartups_Application.Features.Products.Contracts;

public sealed record UpdateProductRequest(
    string Name,
    string? Description,
    decimal Price,
    int Stock,
    DateOnly? ReleaseDate,
    int CategoryId);
