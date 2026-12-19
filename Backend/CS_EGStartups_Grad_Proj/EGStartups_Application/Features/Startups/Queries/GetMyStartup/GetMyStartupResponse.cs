using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EGStartups_Application.Features.Startups.Queries.GetMyStartup
{
    public sealed record GetMyStartupResponse(
    Guid Id,
    string Name,
    string Slug,
    string? Description,
    string? Location,
    string? Phone,
    string? Email,
    DateOnly? LaunchDate,
    string? LogoUrl,
    string? CoverUrl,
    string Status,
    DateTimeOffset CreatedAt
);
}
