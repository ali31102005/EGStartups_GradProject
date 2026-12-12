using EGStartups_Application.Features.Authentication.Contracts;

namespace EGStartups_Application.Common.Interfaces.Authentication;

public interface IAuthenticationService
{
    Task<RegistrationResponse> RegisterAsync(RegisterUserRequest request, CancellationToken cancellationToken);

    Task<AuthResponse> LoginAsync(LoginRequest request, CancellationToken cancellationToken);

    Task<AuthResponse> RefreshAsync(RefreshTokenRequest request, CancellationToken cancellationToken);

    Task LogoutAsync(LogoutRequest request, CancellationToken cancellationToken);

    Task<bool> ConfirmEmailAsync(Guid userId, string token, CancellationToken cancellationToken);
}
