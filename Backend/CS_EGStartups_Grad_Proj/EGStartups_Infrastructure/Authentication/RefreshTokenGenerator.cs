using Microsoft.AspNetCore.WebUtilities;
using System.Security.Cryptography;
using System.Text;

namespace EGStartups_Infrastructure.Authentication
{
    public sealed class RefreshTokenGenerator : IRefreshTokenGenerator
    {
        public GeneratedRefreshToken Generate()
        {
            // Generate 64 cryptographically secure random bytes.
            var randomBytes = RandomNumberGenerator.GetBytes(64);

            // Convert them into a URL-safe string.
            var token = WebEncoders.Base64UrlEncode(randomBytes);

            // Hash the original token before storing it.
            var hashBytes = SHA256.HashData(Encoding.UTF8.GetBytes(token));

            var tokenHash = Convert.ToHexString(hashBytes);

            return new GeneratedRefreshToken(token, tokenHash);
        }

        public string Hash(string token)
        {
            var hashBytes = SHA256.HashData(
                Encoding.UTF8.GetBytes(token));

            return Convert.ToHexString(hashBytes);
        }

    }
}
