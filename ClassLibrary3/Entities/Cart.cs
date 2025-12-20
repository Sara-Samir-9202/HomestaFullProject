using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace HomeFinish.Domain.Entities
{
    public class Cart
    {
    
        [Key]
        public int CartId { get; set; }

        [ForeignKey("User")]
        public string UserId { get; set; } = null!;


        // Relationships
        public User? User { get; set; }
        public ICollection<CartItem> CartItems { get; set; } = new List<CartItem>();
        public DateTime CreatedAt { get; set; }
        public bool IsCheckedOut { get; set; }
    }
}
