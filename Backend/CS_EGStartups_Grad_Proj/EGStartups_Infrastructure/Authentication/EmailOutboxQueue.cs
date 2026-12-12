using EGStartups_Application.Common.Interfaces.Authentication;
using EGStartups_Persistence.Data;
using EGStartups_Persistence.Outbox;
using Microsoft.AspNetCore.DataProtection;

namespace EGStartups_Infrastructure.Authentication;

public sealed class EmailOutboxQueue(
    ApplicationDbContext dbContext,
    IDataProtectionProvider dataProtectionProvider)
    : IEmailOutbox
{
    private readonly IDataProtector _protector =
        dataProtectionProvider.CreateProtector(
            "EGStartups.EmailOutbox.ConfirmationLink");

    public async Task EnqueueConfirmationEmailAsync(
        string email,
        string confirmationLink,
        CancellationToken cancellationToken)
    {
        var now = DateTimeOffset.UtcNow;

        dbContext.EmailOutboxMessages.Add(new EmailOutboxMessage
        {
            Id = Guid.NewGuid(),
            Recipient = email,
            ProtectedConfirmationLink = _protector.Protect(confirmationLink),
            CreatedAt = now,
            NextAttemptAt = now
        });

        await dbContext.SaveChangesAsync(cancellationToken);
    }
}
