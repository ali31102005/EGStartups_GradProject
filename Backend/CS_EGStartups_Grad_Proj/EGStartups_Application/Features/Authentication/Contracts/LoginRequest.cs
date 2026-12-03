namespace EGStartups_Application.Features.Authentication.Contracts;

public sealed record LoginRequest(
    string Email,
    string Password);
