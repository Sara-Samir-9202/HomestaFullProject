using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace HomeFinish.Domain.Entities
{
    public class Cart
    {
        [Key]
        public int CartId { get; set; }

        [Required]
        public string UserId { get; set; } = null!;

        // Relationships
        public User User { get; set; }

        public ICollection<CartItem> CartItems { get; set; } = new List<CartItem>();

        [Required]
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        public DateTime? UpdatedAt { get; set; }

        public bool IsCheckedOut { get; set; } = false;

        // Computed Properties
        [NotMapped]
        public int TotalItems => CartItems.Sum(ci => ci.Quantity);

        [NotMapped]
        public decimal TotalPrice => CartItems.Sum(ci => ci.TotalPrice);
    }
}
