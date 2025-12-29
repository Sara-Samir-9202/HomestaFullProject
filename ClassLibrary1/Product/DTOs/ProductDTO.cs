namespace HomeFinish.Application.Product.DTOs
{
    public class ProductDTO
    {
        public string Name { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public string Color { get; set; } = string.Empty;
        public decimal Price { get; set; }
        public int Rating { get; set; }
        public int Stock { get; set; }
        public int DeliveryTime { get; set; }
        public int SubCategoryId { get; set; }
        public int StoreId { get; set; }
    }
}
