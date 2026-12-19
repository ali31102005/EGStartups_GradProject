using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EGStartups_Application.Features.Startups.Commands.UpdateMyStartup
{
    public sealed record UpdateMyStartupCommand(
    string Name,
    string? Description,
    string? Location,
    string? Phone,
    string? Email,
    DateOnly? LaunchDate
    ) : IRequest;


}
