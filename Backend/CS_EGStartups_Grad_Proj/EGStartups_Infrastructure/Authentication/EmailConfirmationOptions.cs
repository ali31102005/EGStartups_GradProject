namespace EGStartups_Infrastructure.Authentication;

public sealed class EmailConfirmationOptions
{
    public const string SectionName = "EmailConfirmation";

    public string ConfirmationUrl { get; set; } = string.Empty;
}
