namespace HomeFinish.Domain.Entities
{
    public class StoreProduct
    {
        // الحقول الأصلية (موجودة بالفعل - مش هنمسها)
        public int StoreProductId { get; set; }
        public int StoreId { get; set; }
        public int ProductId { get; set; }
        public decimal Price { get; set; }
        public int Stock { get; set; }
        public int DeliveryTime { get; set; }

        // ============================================
        // الحقول الجديدة فقط (إضافات جديدة)
        // ============================================
        public string? ProductName { get; set; }
        public string? Description { get; set; }
        public string? Color { get; set; }
        public int? Rating { get; set; }
        public int? CategoryId { get; set; }
        public int? SubCategoryId { get; set; }

        // Navigation الأصلية (موجودة - مش هنمسها)
        public Store Store { get; set; } = null!;
        public Product Product { get; set; } = null!;

        // ============================================
        // Navigation الجديدة فقط
        // ============================================
        public Category? Category { get; set; }
        public SubCategory? SubCategory { get; set; }
        public ICollection<StoreProductImage> StoreProductImages { get; set; } = new List<StoreProductImage>();
    }
}