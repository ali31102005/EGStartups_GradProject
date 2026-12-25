namespace EGStartups_Application.Features.Products.Contracts;

public sealed record ProductDetailsResponse(
    int Id,
    string Name,
    string? Description,
    decimal Price,
    int Stock,
    bool IsActive,
    DateOnly? ReleaseDate,
    int CategoryId,
    IReadOnlyCollection<ProductImageResponse> Images);

public sealed record ProductImageResponse(
    int Id,
    string ImageUrl,
    string? AltText);
