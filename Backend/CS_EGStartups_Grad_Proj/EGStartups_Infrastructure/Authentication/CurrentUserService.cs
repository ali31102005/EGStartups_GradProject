using EGStartups_Application.Common.Interfaces.Authentication;
using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;

namespace EGStartups_Infrastructure.Authentication
{
    public sealed class CurrentUserService(
    IHttpContextAccessor httpContextAccessor) : ICurrentUserService
    {
        public Guid UserId
        {
            get
            {
                var user = httpContextAccessor.HttpContext?.User;

                var userIdClaim =
                    user?.FindFirst(ClaimTypes.NameIdentifier)
                    ?? user?.FindFirst("sub");

                if (user?.Identity?.IsAuthenticated != true ||
                    userIdClaim is null ||
                    !Guid.TryParse(userIdClaim.Value, out var userId))
                {
                    throw new UnauthorizedAccessException(
                        "Unable to determine the authenticated user.");
                }

                return userId;
            }
        }
    }
}
