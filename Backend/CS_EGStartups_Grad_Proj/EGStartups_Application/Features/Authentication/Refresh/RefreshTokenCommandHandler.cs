using EGStartups_Application.Common.Interfaces.Authentication;
using EGStartups_Application.Features.Authentication.Contracts;
using MediatR;

namespace EGStartups_Application.Features.Authentication.Refresh;

public sealed class RefreshTokenCommandHandler(IAuthenticationService authenticationService)
    : IRequestHandler<RefreshTokenCommand, AuthResponse>
{
    public Task<AuthResponse> Handle(RefreshTokenCommand request, CancellationToken cancellationToken)
    {
        return authenticationService.RefreshAsync(new RefreshTokenRequest(request.RefreshToken), cancellationToken);
    }
}
