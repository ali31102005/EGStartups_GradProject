using EGStartups_Persistence.Identity;

namespace EGStartups_Infrastructure.Authentication
{
    public interface IJwtTokenGenerator
    {
        GeneratedAccessToken GenerateAccessToken(
            ApplicationUser user,
            IList<string> roles);
    }
}
