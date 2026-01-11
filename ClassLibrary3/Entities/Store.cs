using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace HomeFinish.Domain.Entities
{
    public class Store
    {
        [Key]
        public int StoreId { get; set; }

        [Required, MaxLength(100)]
        public string Name { get; set; } = null!;

        [Required, MaxLength(20)]
        public string Phone { get; set; } = null!;

        [MaxLength(100)]
        public string? Email { get; set; }

        [MaxLength(200)]
        public string? Address { get; set; }

        [MaxLength(100)]
        public string? WorkingHours { get; set; }

        public bool HasWhatsapp { get; set; }
        public bool HasSms { get; set; }

        public bool IsActive { get; set; }

        public DateTime CreatedAt { get; set; }
        public DateTime? UpdatedAt { get; set; }

        // Seller
        [Required]
        public string SellerId { get; set; } = null!;
        public User Seller { get; set; } = null!;

        // ✅ Products (One Store -> Many Products)
        public ICollection<Product> Products { get; set; } = new List<Product>();
        public ICollection<Review> Reviews { get; set; } = new List<Review>();

        public ICollection<StoreLocation> StoreLocations { get; set; } = new List<StoreLocation>();
    }
}
