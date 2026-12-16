namespace EGStartups_Domain.Entities;

public sealed class Review
{
    public int Id { get; set; }

    public string Text { get; set; } = string.Empty;

    public int ProductId { get; set; }

    public Guid UserId { get; set; }
}
