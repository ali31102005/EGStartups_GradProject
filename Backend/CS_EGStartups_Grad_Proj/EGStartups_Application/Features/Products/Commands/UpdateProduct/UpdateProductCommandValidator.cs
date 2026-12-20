using FluentValidation;

namespace EGStartups_Application.Features.Products.Commands.UpdateProduct;

public sealed class UpdateProductCommandValidator
    : AbstractValidator<UpdateProductCommand>
{
    public UpdateProductCommandValidator()
    {
        RuleFor(command => command.Id)
            .GreaterThan(0);

        RuleFor(command => command.Name)
            .NotEmpty()
            .MaximumLength(150);

        RuleFor(command => command.Description)
            .MaximumLength(2000);

        RuleFor(command => command.Price)
            .InclusiveBetween(0.01m, 1_000_000m)
            .Must(price => decimal.Round(price, 2) == price)
            .WithMessage("Price must have no more than two decimal places.");

        RuleFor(command => command.Stock)
            .GreaterThanOrEqualTo(0);

        RuleFor(command => command.CategoryId)
            .GreaterThan(0);
    }
}
