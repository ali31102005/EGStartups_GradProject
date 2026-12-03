namespace EGStartups_Persistence.Identity
{
    public sealed class RefreshToken
    {
        public Guid Id { get; set; }

        public Guid UserId { get; set; }

        // Store the SHA-256 hash, never the original token.
        public string TokenHash { get; set; } = string.Empty;

        public DateTimeOffset ExpiresAt { get; set; }

        public DateTimeOffset CreatedAt { get; set; }

        public DateTimeOffset? RevokedAt { get; set; }

        public bool IsRevoked => RevokedAt.HasValue;

        public bool IsExpired => DateTimeOffset.UtcNow >= ExpiresAt;

        public bool IsActive => !IsRevoked && !IsExpired;

        public ApplicationUser User { get; set; } = null!;
    }

}
