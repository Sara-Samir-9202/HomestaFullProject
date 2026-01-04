namespace HomeFinish.Application.ProductImage.DTOs
{
    // For returning multiple images of a product
    public class ProductImageDto
    {
        public int ProductId { get; set; }
        public List<ProductImageItemDto> Images { get; set; } = new List<ProductImageItemDto>();
    }

    // Single image with ID + URL
    public class ProductImageItemDto
    {
        public int ProductImageId { get; set; }
        public string ImageUrl { get; set; } = string.Empty;
    }

    // Response after creating images
    public class CreatedProductImageDto
    {
        public int ProductImageId { get; set; }
        public string ImageUrl { get; set; } = string.Empty;
    }
}
