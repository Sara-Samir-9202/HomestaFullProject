namespace HomeFinish.Application.Product.DTOs
{
    public class ProductDTO
    {
        public int ProductId { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public List<string> Colors { get; set; } = new();
        public decimal Price { get; set; }
        public int Rating { get; set; }
        public int Quantity { get; set; }
        public int Discount { get; set; }
        public int DeliveryTime { get; set; }
        public int SubCategoryId { get; set; }
        public int CategoryId { get; set; }
        public int StoreId { get; set; }
    }
}
