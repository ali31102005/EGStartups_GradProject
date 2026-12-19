using EGStartups_Application.Common.Interfaces.Authentication;
using EGStartups_Application.Common.Interfaces.Persistence;
using MediatR;

namespace EGStartups_Application.Features.Startups.Queries.GetMyStartup
{
    public sealed class GetMyStartupQueryHandler(
    IStartupRepository startupRepository,
    ICurrentUserService currentUserService)
    : IRequestHandler<GetMyStartupQuery, GetMyStartupResponse>
    {
        public async Task<GetMyStartupResponse> Handle(
            GetMyStartupQuery request,
            CancellationToken cancellationToken)
        {
            var ownerUserId = currentUserService.UserId;

            var startup = await startupRepository.GetByOwnerIdAsync(
                ownerUserId,
                cancellationToken);

            if (startup is null)
            {
                throw new KeyNotFoundException(
                    "You haven't created a Dokana yet.");
            }

            return new GetMyStartupResponse(
                startup.Id,
                startup.Name,
                startup.Slug,
                startup.Description,
                startup.Location,
                startup.Phone,
                startup.Email,
                startup.LaunchDate,
                startup.LogoUrl,
                startup.CoverUrl,
                startup.Status.ToString(),
                startup.CreatedAt);
        }
    }
}
