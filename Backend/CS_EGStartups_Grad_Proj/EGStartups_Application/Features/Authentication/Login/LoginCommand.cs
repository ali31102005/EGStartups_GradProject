using EGStartups_Application.Features.Authentication.Contracts;
using MediatR;

namespace EGStartups_Application.Features.Authentication.Login;

public sealed record LoginCommand(string Email, string Password) : IRequest<AuthResponse>;
