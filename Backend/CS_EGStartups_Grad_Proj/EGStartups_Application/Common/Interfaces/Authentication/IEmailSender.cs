namespace EGStartups_Application.Common.Interfaces.Authentication;

public interface IEmailSender
{
    Task SendConfirmationEmailAsync(
        string email,
        string confirmationLink,
        CancellationToken cancellationToken);
}
