using EGStartups_Application.Features.Products.Contracts;
using MediatR;

namespace EGStartups_Application.Features.Products.Queries.GetProducts;

public sealed record GetProductDetailsQuery(int Id)
    : IRequest<ProductDetailsResponse>;
