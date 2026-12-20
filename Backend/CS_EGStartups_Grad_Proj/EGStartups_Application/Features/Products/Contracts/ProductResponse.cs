namespace EGStartups_Application.Features.Products.Contracts;

public sealed record ProductResponse(
    int Id,
    string Name,
    string? Description,
    decimal Price,
    int Stock,
    bool IsActive,
    DateOnly? ReleaseDate,
    int CategoryId);
