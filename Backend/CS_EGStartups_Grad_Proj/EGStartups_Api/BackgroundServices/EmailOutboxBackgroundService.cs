using EGStartups_Application.Common.Interfaces.Authentication;
using EGStartups_Persistence.Data;
using Microsoft.AspNetCore.DataProtection;
using Microsoft.EntityFrameworkCore;

namespace EGStartups_Api.BackgroundServices;

public sealed class EmailOutboxBackgroundService(
    IServiceScopeFactory serviceScopeFactory,
    IDataProtectionProvider dataProtectionProvider,
    ILogger<EmailOutboxBackgroundService> logger)
    : BackgroundService
{
    private const int BatchSize = 10;

    private readonly IDataProtector _protector =
        dataProtectionProvider.CreateProtector(
            "EGStartups.EmailOutbox.ConfirmationLink");

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        while (!stoppingToken.IsCancellationRequested)
        {
            try
            {
                await ProcessBatchAsync(stoppingToken);
            }
            catch (OperationCanceledException) when (stoppingToken.IsCancellationRequested)
            {
                break;
            }
            catch (Exception exception)
            {
                logger.LogError(exception, "Failed to process the email outbox batch.");
            }

            try
            {
                await Task.Delay(TimeSpan.FromSeconds(5), stoppingToken);
            }
            catch (OperationCanceledException) when (stoppingToken.IsCancellationRequested)
            {
                break;
            }
        }
    }

    private async Task ProcessBatchAsync(CancellationToken cancellationToken)
    {
        using var scope = serviceScopeFactory.CreateScope();
        var dbContext = scope.ServiceProvider
            .GetRequiredService<ApplicationDbContext>();
        var emailSender = scope.ServiceProvider
            .GetRequiredService<IEmailSender>();

        var now = DateTimeOffset.UtcNow;
        var messageIds = await dbContext.EmailOutboxMessages
            .AsNoTracking()
            .Where(message =>
                message.SentAt == null &&
                message.NextAttemptAt <= now &&
                (message.LockedUntil == null || message.LockedUntil < now))
            .OrderBy(message => message.CreatedAt)
            .Select(message => message.Id)
            .Take(BatchSize)
            .ToArrayAsync(cancellationToken);

        foreach (var messageId in messageIds)
        {
            now = DateTimeOffset.UtcNow;
            var claimed = await dbContext.EmailOutboxMessages
                .Where(message =>
                    message.Id == messageId &&
                    message.SentAt == null &&
                    message.NextAttemptAt <= now &&
                    (message.LockedUntil == null || message.LockedUntil < now))
                .ExecuteUpdateAsync(
                    setters => setters.SetProperty(
                        message => message.LockedUntil,
                        now.AddMinutes(2)),
                    cancellationToken);

            if (claimed == 0)
            {
                continue;
            }

            var message = await dbContext.EmailOutboxMessages
                .SingleAsync(item => item.Id == messageId, cancellationToken);

            try
            {
                var confirmationLink =
                    _protector.Unprotect(message.ProtectedConfirmationLink);
                await emailSender.SendConfirmationEmailAsync(
                    message.Recipient,
                    confirmationLink,
                    cancellationToken);

                message.SentAt = DateTimeOffset.UtcNow;
                message.LastError = null;
                message.LockedUntil = null;
            }
            catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested)
            {
                throw;
            }
            catch (Exception exception)
            {
                message.Attempts++;
                message.NextAttemptAt = DateTimeOffset.UtcNow.AddMinutes(
                    Math.Min(Math.Pow(2, message.Attempts), 60));
                message.LockedUntil = null;
                var diagnostic = $"{exception.GetType().Name}: {exception.GetBaseException().Message}";
                message.LastError = diagnostic.Length <= 500
                    ? diagnostic
                    : diagnostic[..500];

                logger.LogError(
                    exception,
                    "Failed to send confirmation email for outbox message {MessageId}. Attempt {Attempt}.",
                    message.Id,
                    message.Attempts);
            }

            await dbContext.SaveChangesAsync(cancellationToken);
        }
    }
}
