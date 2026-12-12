namespace EGStartups_Application.Common.Interfaces.Authentication;

public interface IEmailOutbox
{
    Task EnqueueConfirmationEmailAsync(
        string email,
        string confirmationLink,
        CancellationToken cancellationToken);
}
