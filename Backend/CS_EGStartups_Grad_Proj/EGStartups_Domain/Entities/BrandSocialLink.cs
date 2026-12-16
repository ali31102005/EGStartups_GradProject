namespace EGStartups_Domain.Entities;

public sealed class BrandSocialLink
{
    public Guid Id { get; set; }

    public Guid StartupId { get; set; }

    public string Platform { get; set; } = string.Empty;

    public string Url { get; set; } = string.Empty;
}
