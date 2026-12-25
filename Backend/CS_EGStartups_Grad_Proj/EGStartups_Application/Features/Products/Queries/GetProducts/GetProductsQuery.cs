using MediatR;

namespace EGStartups_Application.Features.Products.Queries.GetProducts;

public sealed record GetProductsQuery(
    string? Search = null,
    int? CategoryId = null,
    Guid? StartupId = null,
    decimal? MinPrice = null,
    decimal? MaxPrice = null,
    ProductSortBy SortBy = ProductSortBy.Newest,
    int PageNumber = 1,
    int PageSize = 10) : IRequest<GetProductsResponse>;
