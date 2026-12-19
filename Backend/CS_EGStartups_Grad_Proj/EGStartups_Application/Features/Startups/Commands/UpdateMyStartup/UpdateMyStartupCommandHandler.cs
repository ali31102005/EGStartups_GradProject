using EGStartups_Application.Common.Interfaces.Authentication;
using EGStartups_Application.Common.Interfaces.Persistence;
using MediatR;

namespace EGStartups_Application.Features.Startups.Commands.UpdateMyStartup
{
    public sealed class UpdateMyStartupCommandHandler(
    IStartupRepository startupRepository,
    ICurrentUserService currentUserService)
    : IRequestHandler<UpdateMyStartupCommand>
    {
        public async Task Handle(
            UpdateMyStartupCommand request,
            CancellationToken cancellationToken)
        {
            var ownerUserId = currentUserService.UserId;

            var startup = await startupRepository.GetTrackedByOwnerIdAsync(
                ownerUserId,
                cancellationToken);

            if (startup is null)
            {
                throw new KeyNotFoundException(
                    "You haven't created a Dokana yet.");
            }

            startup.Name = request.Name.Trim();
            startup.Description = request.Description?.Trim();
            startup.Location = request.Location?.Trim();
            startup.Phone = request.Phone?.Trim();
            startup.Email = request.Email?.Trim();
            startup.LaunchDate = request.LaunchDate;

            await startupRepository.SaveChangesAsync(cancellationToken);
        }
    }


}
