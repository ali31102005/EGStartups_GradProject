using FluentValidation;

namespace EGStartups_Application.Features.Products.Commands.CreateProduct;

public sealed class CreateProductCommandValidator
    : AbstractValidator<CreateProductCommand>
{
    public CreateProductCommandValidator()
    {
        RuleFor(command => command.Name)
            .NotEmpty()
            .MaximumLength(150);

        RuleFor(command => command.Description)
            .MaximumLength(2000);

        RuleFor(command => command.Price)
            .InclusiveBetween(0.01m, 1_000_000m)
            .Must(HaveAtMostTwoDecimalPlaces)
            .WithMessage("Price must have no more than two decimal places.");

        RuleFor(command => command.Stock)
            .GreaterThanOrEqualTo(0);

        RuleFor(command => command.CategoryId)
            .GreaterThan(0);
    }

    private static bool HaveAtMostTwoDecimalPlaces(decimal price)
    {
        return decimal.Round(price, 2) == price;
    }
}
