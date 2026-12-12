using EGStartups_Application.Features.Authentication.Contracts;
using MediatR;

namespace EGStartups_Application.Features.Authentication.Register;

public sealed record RegisterUserCommand(
    string Email,
    string Password,
    string ConfirmPassword
    //string DisplayName
    ) : IRequest<RegistrationResponse>;
