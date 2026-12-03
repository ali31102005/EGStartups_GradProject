using EGStartups_Application.Common.Interfaces.Authentication;
using EGStartups_Application.Features.Authentication.Contracts;
using MediatR;

namespace EGStartups_Application.Features.Authentication.Logout;

public sealed class LogoutCommandHandler(IAuthenticationService authenticationService)
    : IRequestHandler<LogoutCommand>
{
    public Task Handle(LogoutCommand request, CancellationToken cancellationToken)
    {
        return authenticationService.LogoutAsync(new LogoutRequest(request.RefreshToken), cancellationToken);
    }
}
