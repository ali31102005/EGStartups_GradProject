using FluentValidation;

namespace EGStartups_Application.Features.Products.Commands.SetProductStatus;

public sealed class SetProductStatusCommandValidator
    : AbstractValidator<SetProductStatusCommand>
{
    public SetProductStatusCommandValidator()
    {
        RuleFor(command => command.Id)
            .GreaterThan(0);
    }
}
