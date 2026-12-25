
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EGStartups_Domain.Entities
{
    public sealed class Product
    {
        public int Id { get; set; }

        public Guid StartupId { get; set; }
        
        public string Name { get; set; } = string.Empty;
        
        [MaxLength(2000)] public string? Description { get; set; }
        
        [Range(0.01, 1000000)] public decimal Price { get; set; }
        
        [Range(0, int.MaxValue)] public int Stock { get; set; }
        
        public int AmountOfPurchases { get; set; }
        
        public DateOnly? ReleaseDate { get; set; }
        
        public bool IsActive { get; private set; } = true;

        public void SetActive(bool isActive)
        {
            IsActive = isActive;
        }

        public int CategoryId { get; set; }
        public Category Category { get; set; } = null!;

        public ICollection<ProductImage> Images { get; set; } =
            new List<ProductImage>();

        public ICollection<ProductVariant> Variants { get; set; } =
            new List<ProductVariant>();
    }
}
