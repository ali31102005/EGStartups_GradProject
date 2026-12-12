using MediatR;

namespace EGStartups_Application.Features.Authentication.ConfirmEmail;

public sealed record ConfirmEmailCommand(Guid UserId, string Token) : IRequest<bool>;
