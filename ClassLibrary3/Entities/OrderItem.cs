using System.ComponentModel.DataAnnotations.Schema;

namespace HomeFinish.Domain.Entities
{
    public class OrderItem
    {
        public int OrderItemId { get; set; }
        public int Quantity { get; set; }
        public decimal FinalPrice { get; set; } //Price After discount
        public decimal OriginalPrice { get; set; } // Price BEFORE discount
        public int DiscountPercentage { get; set; } // Discount applied (e.g., 10 for 10%)
        public string ProductColor { get; set; }
        public string ProductImage { get; set; }
        public int OrderId { get; set; }
        public Order Order { get; set; }
        [ForeignKey("Product")]
        public int ProductId { get; set; }
        public Product Product { get; set; }
    }
}