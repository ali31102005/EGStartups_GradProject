namespace EGStartups_Domain.Entities;

public sealed class ProductVariant
{
    public int Id { get; set; }

    public int ProductId { get; set; }

    public string Sku { get; set; } = string.Empty;

    public string VariantName { get; set; } = string.Empty;

    public string Attributes { get; set; } = "{}";

    public int Stock { get; set; }

    public decimal? PriceOverride { get; set; }
}
