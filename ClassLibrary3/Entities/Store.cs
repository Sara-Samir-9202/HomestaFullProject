using HomeFinish.Domain.Entities;
using System.ComponentModel.DataAnnotations;

namespace HomeFinish.Domain.Entities
{
    public class Store
    {
        [Key]
        public int StoreId { get; set; }

        [Required, MaxLength(100)]
        public string? Name { get; set; }

        [Required, MaxLength(20)]
        public string? Phone { get; set; }

        // Relationships
        public ICollection<StoreLocation> StoreLocations { get; set; } = new List<StoreLocation>();
        public ICollection<Product> Product { get; set; } = new List<Product>();
        //public ICollection<StoreProduct> StoreProducts { get; set; } = new List<StoreProduct>();
    }

}


