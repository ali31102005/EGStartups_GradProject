using MediatR;

namespace EGStartups_Application.Features.Startups.Queries.GetStartups
{
    public sealed record GetStartupsQuery(
    int PageNumber = 1,
    int PageSize = 10,
    string? Search = null
) : IRequest<GetStartupsResponse>;



}
