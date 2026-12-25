using EGStartups_Application.Features.Products.Contracts;

namespace EGStartups_Application.Features.Products.Queries.GetProducts;

public sealed record GetProductsResponse(
    IReadOnlyCollection<ProductResponse> Products,
    int PageNumber,
    int PageSize,
    int TotalCount);
