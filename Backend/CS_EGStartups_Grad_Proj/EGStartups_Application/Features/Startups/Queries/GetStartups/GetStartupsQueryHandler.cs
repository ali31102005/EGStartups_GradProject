using EGStartups_Application.Common.Interfaces.Persistence;
using MediatR;

namespace EGStartups_Application.Features.Startups.Queries.GetStartups
{
    public sealed class GetStartupsQueryHandler(
    IStartupRepository startupRepository)
    : IRequestHandler<GetStartupsQuery, GetStartupsResponse>
    {
        public async Task<GetStartupsResponse> Handle(
            GetStartupsQuery request,
            CancellationToken cancellationToken)
        {
            var (startups, totalCount) =
                await startupRepository.GetPagedAsync(
                    request.PageNumber,
                    request.PageSize,
                    request.Search,
                    cancellationToken);

            var startupItems = startups
                .Select(startup => new StartupListItem(
                    startup.Id,
                    startup.Name,
                    startup.Slug,
                    startup.Description,
                    startup.Location,
                    startup.LogoUrl,
                    startup.CoverUrl
                ))
                .ToList();

            return new GetStartupsResponse(
                startupItems,
                request.PageNumber,
                request.PageSize,
                totalCount
            );
        }
    }



}
