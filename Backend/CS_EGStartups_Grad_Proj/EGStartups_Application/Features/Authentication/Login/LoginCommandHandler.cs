using EGStartups_Application.Common.Interfaces.Authentication;
using EGStartups_Application.Features.Authentication.Contracts;
using MediatR;

namespace EGStartups_Application.Features.Authentication.Login;

public sealed class LoginCommandHandler(IAuthenticationService authenticationService)
    : IRequestHandler<LoginCommand, AuthResponse>
{
    public Task<AuthResponse> Handle(LoginCommand request, CancellationToken cancellationToken)
    {
        return authenticationService.LoginAsync(
            new LoginRequest(request.Email, request.Password),
            cancellationToken);
    }
}
