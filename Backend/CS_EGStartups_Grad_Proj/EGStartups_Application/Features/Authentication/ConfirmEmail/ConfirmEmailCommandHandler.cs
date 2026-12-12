using EGStartups_Application.Common.Interfaces.Authentication;
using MediatR;

namespace EGStartups_Application.Features.Authentication.ConfirmEmail;

public sealed class ConfirmEmailCommandHandler(IAuthenticationService authenticationService)
    : IRequestHandler<ConfirmEmailCommand, bool>
{
    public Task<bool> Handle(
        ConfirmEmailCommand request,
        CancellationToken cancellationToken)
    {
        return authenticationService.ConfirmEmailAsync(
            request.UserId,
            request.Token,
            cancellationToken);
    }
}
