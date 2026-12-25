namespace EGStartups_Application.Features.Products.Contracts;

public sealed record CreateProductImageRequest(
    string ImageUrl,
    string? AltText);
