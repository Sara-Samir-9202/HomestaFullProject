using Microsoft.AspNetCore.Http;


namespace HomeFinish.Application.ProductImage.DTOs
{
    public class ProductImageDto
    {
        public int ProductImageId { get; set; }      
        public int ProductId { get; set; }           
        public IFormFile? Image { get; set; }        
        public string? FileName { get; set; }        
        public string? ImageUrl { get; set; }        
    }
}
