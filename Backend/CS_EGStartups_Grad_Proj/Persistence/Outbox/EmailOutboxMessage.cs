namespace EGStartups_Persistence.Outbox;

public sealed class EmailOutboxMessage
{
    public Guid Id { get; set; }

    public string Recipient { get; set; } = string.Empty;

    public string ProtectedConfirmationLink { get; set; } = string.Empty;

    public DateTimeOffset CreatedAt { get; set; }

    public DateTimeOffset NextAttemptAt { get; set; }

    public DateTimeOffset? LockedUntil { get; set; }

    public DateTimeOffset? SentAt { get; set; }

    public int Attempts { get; set; }

    public string? LastError { get; set; }
}
