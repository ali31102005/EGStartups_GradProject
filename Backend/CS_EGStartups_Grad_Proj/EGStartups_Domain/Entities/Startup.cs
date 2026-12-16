namespace EGStartups_Domain.Entities;

public sealed class Startup
{
    public Guid Id { get; set; }

    public Guid OwnerUserId { get; set; }

    public string Name { get; set; } = string.Empty;

    public string? Location { get; set; }

    public string? Phone { get; set; }

    public string? Email { get; set; }

    public DateOnly? LaunchDate { get; set; }

    public StartupStatus Status { get; set; } = StartupStatus.Pending;

    public string Slug { get; set; } = string.Empty;

    public string? CoverUrl { get; set; }

    public string? LogoUrl { get; set; }

    public string? Description { get; set; }

    public DateTimeOffset CreatedAt { get; set; } = DateTimeOffset.UtcNow;
}

public enum StartupStatus
{
    Pending = 1,
    Approved = 2,
    Rejected = 3,
    Suspended = 4
}
