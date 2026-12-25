using FluentValidation;

namespace EGStartups_Application.Features.Products.Queries.GetProducts;

public sealed class GetProductsQueryValidator : AbstractValidator<GetProductsQuery>
{
    public GetProductsQueryValidator()
    {
        RuleFor(query => query.Search)
            .MaximumLength(150);

        RuleFor(query => query.CategoryId)
            .GreaterThan(0)
            .When(query => query.CategoryId.HasValue);

        RuleFor(query => query.StartupId)
            .NotEqual(Guid.Empty)
            .When(query => query.StartupId.HasValue);

        RuleFor(query => query.MinPrice)
            .GreaterThanOrEqualTo(0)
            .When(query => query.MinPrice.HasValue);

        RuleFor(query => query.MaxPrice)
            .GreaterThanOrEqualTo(0)
            .When(query => query.MaxPrice.HasValue);

        RuleFor(query => query)
            .Must(query =>
                !query.MinPrice.HasValue
                || !query.MaxPrice.HasValue
                || query.MinPrice <= query.MaxPrice)
            .WithMessage("Minimum price must be less than or equal to maximum price.");

        RuleFor(query => query.SortBy)
            .IsInEnum();

        RuleFor(query => query.PageNumber)
            .GreaterThan(0);

        RuleFor(query => query.PageSize)
            .InclusiveBetween(1, 50);
    }
}
