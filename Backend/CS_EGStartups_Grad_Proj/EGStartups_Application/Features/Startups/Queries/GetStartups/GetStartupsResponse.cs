using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EGStartups_Application.Features.Startups.Queries.GetStartups
{
    public sealed record GetStartupsResponse(
    IReadOnlyCollection<StartupListItem> Startups,
    int PageNumber,
    int PageSize,
    int TotalCount
);

    public sealed record StartupListItem(
        Guid Id,
        string Name,
        string Slug,
        string? Description,
        string? Location,
        string? LogoUrl,
        string? CoverUrl
    );
}
