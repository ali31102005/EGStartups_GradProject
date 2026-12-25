using EGStartups_Application.Features.Products.Contracts;
using MediatR;

namespace EGStartups_Application.Features.Products.Queries.GetMyProduct;

public sealed record GetMyProductQuery(int Id) : IRequest<ProductDetailsResponse>;
