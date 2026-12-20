using MediatR;

namespace EGStartups_Application.Features.Products.Commands.SetProductStatus;

public sealed record SetProductStatusCommand(int Id, bool IsActive) : IRequest;
