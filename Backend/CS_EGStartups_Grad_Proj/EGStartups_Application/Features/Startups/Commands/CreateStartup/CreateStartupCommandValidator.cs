using FluentValidation;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EGStartups_Application.Features.Startups.Commands.CreateStartup
{
    public sealed class CreateStartupCommandValidator
    : AbstractValidator<CreateStartupCommand>
    {
        public CreateStartupCommandValidator()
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
