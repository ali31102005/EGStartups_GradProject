using FluentValidation;

namespace EGStartups_Application.Features.Startups.Queries.GetStartups
{
    public sealed class GetStartupsQueryValidator
    : AbstractValidator<GetStartupsQuery>
    {
        public GetStartupsQueryValidator()
        {
            RuleFor(x => x.PageNumber)
                .GreaterThan(0);

            RuleFor(x => x.PageSize)
                .InclusiveBetween(1, 50);

            RuleFor(x => x.Search)
                .MaximumLength(150);
        }
    }
}
