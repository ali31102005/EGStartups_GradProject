using FluentValidation;

namespace EGStartups_Application.Features.Products.Queries.GetProducts;

public sealed class GetProductDetailsQueryValidator
    : AbstractValidator<GetProductDetailsQuery>
{
    public GetProductDetailsQueryValidator()
    {
        RuleFor(query => query.Id)
            .GreaterThan(0);
    }
}
