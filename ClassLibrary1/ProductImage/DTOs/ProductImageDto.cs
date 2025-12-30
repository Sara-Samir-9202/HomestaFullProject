namespace HomeFinish.Application.ProductImage.DTOs
{
    public class ProductImageDto
    {
        public int ProductId { get; set; }
        public List<string> ImageUrls { get; set; } = new List<string>();
    }
}
