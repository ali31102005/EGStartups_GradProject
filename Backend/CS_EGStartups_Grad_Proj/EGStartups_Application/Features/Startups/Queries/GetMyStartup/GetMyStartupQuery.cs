using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EGStartups_Application.Features.Startups.Queries.GetMyStartup
{
    public sealed record GetMyStartupQuery
    : IRequest<GetMyStartupResponse>;
}
