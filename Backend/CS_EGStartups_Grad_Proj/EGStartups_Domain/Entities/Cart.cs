namespace EGStartups_Domain.Entities;

public sealed class Cart
{
    public int Id { get; set; }

    public Guid UserId { get; set; }

    public DateTimeOffset CreatedAt { get; set; } = DateTimeOffset.UtcNow;

    public ICollection<CartItem> Items { get; set; } = 
        new List<CartItem>();

}
