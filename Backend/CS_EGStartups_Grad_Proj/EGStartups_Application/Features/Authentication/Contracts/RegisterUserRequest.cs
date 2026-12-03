namespace EGStartups_Application.Features.Authentication.Contracts;

public sealed record RegisterUserRequest(
    string Email,
    string Password
    //string DisplayName
    );
