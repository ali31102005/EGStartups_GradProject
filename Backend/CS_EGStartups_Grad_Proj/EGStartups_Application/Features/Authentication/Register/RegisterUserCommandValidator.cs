using FluentValidation;

namespace EGStartups_Application.Features.Authentication.Register;

public sealed class RegisterUserCommandValidator : AbstractValidator<RegisterUserCommand>
{
    public RegisterUserCommandValidator()
    {
        RuleFor(command => command.Email)
            .NotEmpty()
            .EmailAddress()
            .MaximumLength(256);

        //RuleFor(command => command.DisplayName)
        //    .NotEmpty()
        //    .MaximumLength(100);

        RuleFor(command => command.Password)
            .NotEmpty()
            .MinimumLength(8)
            .MaximumLength(100)
            .Must(password => password is not null && password.Any(char.IsUpper))
                .WithMessage("Password must contain an uppercase letter.")
            .Must(password => password is not null && password.Any(char.IsLower))
                .WithMessage("Password must contain a lowercase letter.")
            .Must(password => password is not null && password.Any(char.IsDigit))
                .WithMessage("Password must contain a digit.")
            .Must(password => password is not null &&
                password.Any(character => !char.IsLetterOrDigit(character)))
                .WithMessage("Password must contain a special character.");


        RuleFor(command => command.ConfirmPassword)
            .NotEmpty()
            .Equal(command => command.Password)
            .WithMessage("Password confirmation must match the password.");
    }
}
