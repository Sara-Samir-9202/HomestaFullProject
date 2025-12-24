namespace HomeFinish.Application.StoreProduct.DTOs
{
    public class StoreProductDto
    {
        public int StoreProductId { get; set; }
        public int StoreId { get; set; }
        public string StoreName { get; set; } = string.Empty;

        public int ProductId { get; set; }
        public string ProductName { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public string? Color { get; set; }
        public int? Rating { get; set; }

        public decimal Price { get; set; }
        public int Stock { get; set; }
        public int DeliveryTime { get; set; }

        public int CategoryId { get; set; }
        public string CategoryName { get; set; } = string.Empty;
        public int SubCategoryId { get; set; }
        public string SubCategoryName { get; set; } = string.Empty;

      
        public List<StoreProductImageDto> Images { get; set; } = new();
 
        public decimal? OriginalProductPrice { get; set; }
    }

    public class StoreProductImageDto
    {
        public int StoreProductImageId { get; set; }
        public string ImageUrl { get; set; } = string.Empty;
        public string FileName { get; set; } = string.Empty;
    }
}