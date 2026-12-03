namespace EGStartups_Application.Features.Authentication.Contracts;

public sealed record AuthResponse(
    Guid UserId,
    string Email,
    //string DisplayName,
    IReadOnlyCollection<string> Roles,
    string AccessToken,
    DateTimeOffset AccessTokenExpiresAt,
    string RefreshToken,
    DateTimeOffset RefreshTokenExpiresAt);
