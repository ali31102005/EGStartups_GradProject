using EGStartups_Persistence.Data;
using Microsoft.EntityFrameworkCore;

namespace EGStartups_Api.BackgroundServices;

public sealed class UnconfirmedUserCleanupBackgroundService(
    IServiceScopeFactory serviceScopeFactory,
    ILogger<UnconfirmedUserCleanupBackgroundService> logger)
    : BackgroundService
{
    private static readonly TimeSpan AccountLifetime = TimeSpan.FromMinutes(15);
    private static readonly TimeSpan CleanupInterval = TimeSpan.FromSeconds(30);

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        using var timer = new PeriodicTimer(CleanupInterval);

        do
        {
            try
            {
                await DeleteExpiredUsersAsync(stoppingToken);
            }
            catch (OperationCanceledException) when (stoppingToken.IsCancellationRequested)
            {
                break;
            }
            catch (Exception exception)
            {
                logger.LogError(exception, "Failed to clean up expired unconfirmed users.");
            }
        }
        while (await timer.WaitForNextTickAsync(stoppingToken));
    }

    private async Task DeleteExpiredUsersAsync(CancellationToken cancellationToken)
    {
        using var scope = serviceScopeFactory.CreateScope();
        var dbContext = scope.ServiceProvider
            .GetRequiredService<ApplicationDbContext>();
        var cutoff = DateTimeOffset.UtcNow.Subtract(AccountLifetime);

        var expiredUsers = await dbContext.Users
            .Where(user =>
                !user.EmailConfirmed &&
                user.RegisteredAt != null &&
                user.RegisteredAt <= cutoff)
            .ToListAsync(cancellationToken);

        if (expiredUsers.Count == 0)
        {
            return;
        }

        await using var transaction =
            await dbContext.Database.BeginTransactionAsync(cancellationToken);

        var emailAddresses = expiredUsers
            .Select(user => user.Email)
            .Where(email => email != null)
            .ToArray();

        await dbContext.EmailOutboxMessages
            .Where(message => emailAddresses.Contains(message.Recipient))
            .ExecuteDeleteAsync(cancellationToken);

        dbContext.Users.RemoveRange(expiredUsers);
        await dbContext.SaveChangesAsync(cancellationToken);
        await transaction.CommitAsync(cancellationToken);

        logger.LogInformation(
            "Deleted {UserCount} unconfirmed users older than {LifetimeMinutes} minutes.",
            expiredUsers.Count,
            AccountLifetime.TotalMinutes);
    }
}
