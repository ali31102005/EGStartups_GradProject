using EGStartups_Application.Common.Interfaces.Authentication;
using EGStartups_Application.Features.Authentication.Contracts;
using MediatR;

namespace EGStartups_Application.Features.Authentication.Register;

public sealed class RegisterUserCommandHandler(IAuthenticationService authenticationService)
    : IRequestHandler<RegisterUserCommand, RegistrationResponse>
{
    public Task<RegistrationResponse> Handle(
        RegisterUserCommand request,
        CancellationToken cancellationToken)
    {
        var registerRequest = new RegisterUserRequest(
            request.Email,
            request.Password
            //request.DisplayName
            );

        return authenticationService.RegisterAsync(registerRequest, cancellationToken);
    }
}
