namespace EGStartups_Domain.Entities;

public sealed class UserAddress
{
    public Guid Id { get; set; }

    public Guid UserId { get; set; }

    public string Country { get; set; } = string.Empty;

    public string Governorate { get; set; } = string.Empty;

    public string City { get; set; } = string.Empty;
}
