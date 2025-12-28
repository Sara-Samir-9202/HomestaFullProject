using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace HomeFinish.Domain.Entities
{
    public class Product
    {
        [Key]
        public int ProductId { get; set; }
        [ForeignKey("SubCategory")]
        public int SubCategoryId { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
        public string Color { get; set; }
        public decimal Price { get; set; }
        public int? Rating { get; set; }

        [Range(0, 100)]

        [Column(TypeName = "decimal(18,2)")]
        public decimal? Discount { get; set; }
        public int Quantity { get; set; } = 1;
        public SubCategory SubCategory { get; set; }
        public ICollection<StoreProduct> StoreProducts { get; set; }
        public ICollection<ProductImage> ProductImage { get; set; }
        public ICollection<PackageItem> PackageItems { get; set; }
        public ICollection<Review> Reviews { get; set; }

        public ICollection<CartItem> CartItems { get; set; }
        public ICollection<OrderItem> OrderItems { get; set; }




    }
}








