using FluentValidation;

namespace EGStartups_Application.Features.Startups.Commands.UpdateMyStartup
{
    public sealed class UpdateMyStartupCommandValidator
    : AbstractValidator<UpdateMyStartupCommand>
    {
        public UpdateMyStartupCommandValidator()
        {
            RuleFor(x => x.Name)
                .NotEmpty()
                .MaximumLength(150);

            RuleFor(x => x.Description)
                .MaximumLength(2000);

            RuleFor(x => x.Location)
                .MaximumLength(300);

            RuleFor(x => x.Phone)
                .MaximumLength(32);

            RuleFor(x => x.Email)
                .EmailAddress()
                .When(x => !string.IsNullOrWhiteSpace(x.Email))
                .MaximumLength(256);
        }
    }

}
