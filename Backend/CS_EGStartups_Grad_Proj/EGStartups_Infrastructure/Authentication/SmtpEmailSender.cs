using EGStartups_Application.Common.Interfaces.Authentication;
using MailKit;
using MailKit.Net.Smtp;
using MailKit.Security;
using Microsoft.Extensions.Options;
using MimeKit;
using System.Net;

namespace EGStartups_Infrastructure.Authentication;

public sealed class SmtpEmailSender(IOptions<SmtpOptions> smtpOptions)
    : IEmailSender
{
    private readonly SmtpOptions _options = smtpOptions.Value;

    public async Task SendConfirmationEmailAsync(
        string email,
        string confirmationLink,
        CancellationToken cancellationToken)
    {
        ValidateOptions();

        var message = new MimeMessage();
        message.From.Add(new MailboxAddress(_options.FromName, _options.FromAddress));
        message.To.Add(MailboxAddress.Parse(email));
        message.Subject = "Confirm your EGStartups account";

        var encodedLink = WebUtility.HtmlEncode(confirmationLink);
        message.Body = new BodyBuilder
        {
            TextBody = $"Confirm your EGStartups account by opening this link:\n\n{confirmationLink}",
            HtmlBody = $"<p>Confirm your EGStartups account:</p><p><a href=\"{encodedLink}\">Confirm email</a></p>"
        }.ToMessageBody();

        using var client = new SmtpClient();
        await client.ConnectAsync(
            _options.Host,
            _options.Port,
            SecureSocketOptions.StartTls,
            cancellationToken);
        await client.AuthenticateAsync(
            _options.UserName,
            _options.Password,
            cancellationToken);
        await client.SendAsync(message, cancellationToken);
        await client.DisconnectAsync(true, cancellationToken);
    }

    private void ValidateOptions()
    {
        if (string.IsNullOrWhiteSpace(_options.Host) ||
            _options.Port is < 1 or > 65535 ||
            string.IsNullOrWhiteSpace(_options.UserName) ||
            string.IsNullOrWhiteSpace(_options.Password) ||
            string.IsNullOrWhiteSpace(_options.FromAddress))
        {
            throw new InvalidOperationException(
                "SMTP settings are incomplete. Configure Smtp:Host, Smtp:Port, Smtp:UserName, Smtp:Password, and Smtp:FromAddress.");
        }
    }
}
