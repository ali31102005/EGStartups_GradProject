using EGStartups_Application.Features.Products.Contracts;
using MediatR;

namespace EGStartups_Application.Features.Products.Queries.GetMyProducts;

public sealed record GetMyProductsQuery : IRequest<IReadOnlyCollection<ProductResponse>>;
