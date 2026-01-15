using System.ComponentModel.DataAnnotations;

namespace HomeFinish.Domain.Entities
{
    public class Product
    {
        [Key]
        public int ProductId { get; set; }
        [Required]
        public string Name { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public decimal Price { get; set; }
        public int Rating { get; set; }
        public bool IsDeleted { get; set; }
        public DateTime? DeletedAt { get; set; }

        public int Quantity { get; set; }
        public int Discount { get; set; }
        public int DeliveryTime { get; set; }
        public int SubCategoryId { get; set; }
        public SubCategory SubCategory { get; set; }
        public int StoreId { get; set; }
        public Store Store { get; set; }
        public int CategoryId { get; set; }
        public Category Category{ get; set; } 

        public ICollection<ProductImage> ProductImage { get; set; }
            = new List<ProductImage>();
        public ICollection<ColorProduct> Colors { get; set; }
            = new List<ColorProduct>();

        //public ICollection<StoreProduct> StoreProducts { get; set; }
        //    = new List<StoreProduct>();

        public ICollection<PackageItem> PackageItems { get; set; }
            = new List<PackageItem>();

        public ICollection<Review> Reviews { get; set; }
            = new List<Review>();

        public ICollection<CartItem> CartItems { get; set; }
            = new List<CartItem>();

        public ICollection<OrderItem> OrderItems { get; set; }
            = new List<OrderItem>();
    }
}
