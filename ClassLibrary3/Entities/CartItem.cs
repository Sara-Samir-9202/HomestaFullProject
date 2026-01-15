using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace HomeFinish.Domain.Entities
{
    public class CartItem
    {
        [Key]
        public int CartItemId { get; set; }

        [Required]
        public int CartId { get; set; }

        // Relationships
        public Cart Cart { get; set; } = null!;

        [Required]
        public int ProductId { get; set; }
        public int? ColorId { get; set; }
        public ColorProduct? Color { get; set; }
        //public string ProductImageUrl { get; set; }

        public Product Product { get; set; } = null!;

        [Required]
        [Range(1, 100)]
        public int Quantity { get; set; } = 1;

        [Required]
        [Column(TypeName = "decimal(18,2)")]
        public decimal UnitPrice { get; set; }

        public DateTime AddedAt { get; set; } = DateTime.UtcNow;

        // Computed Properties
        [NotMapped]
        public decimal TotalPrice => UnitPrice * Quantity;

        [NotMapped]
        public decimal FinalPrice
        {
            get
            {
                var price = UnitPrice;

                if ( Product.Discount > 0)
                {
                    price -= price * Product.Discount / 100;
                }

                return price * Quantity;
            }
        }
    }
}
