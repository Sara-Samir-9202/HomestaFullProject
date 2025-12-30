using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace HomeFinish.Domain.Entities
{
    public class Store
    {

        [Key]
        public int StoreId { get; set; }

        [Required, MaxLength(100)]
        public string Name { get; set; }

        [Required, MaxLength(20)]
        public string Phone { get; set; }

        [MaxLength(100)]
        public string Email { get; set; }

        [MaxLength(200)]
        public string Address { get; set; }

        [MaxLength(100)]
        public string WorkingHours { get; set; }

        public bool HasWhatsapp { get; set; } = false;
        public bool HasSms { get; set; } = false;

        public bool IsActive { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime? UpdatedAt { get; set; }
        // Relationships

        // Seller Relationship
        [Required]
        public string SellerId { get; set; }
        public User Seller { get; set; }
        public ICollection<StoreLocation> StoreLocations { get; set; } = new List<StoreLocation>();
        public ICollection<StoreProduct> StoreProducts { get; set; } = new List<StoreProduct>();
        public ICollection<Review> Reviews { get; set; } = new List<Review>();

    }

}


