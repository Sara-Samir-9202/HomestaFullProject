using Microsoft.AspNetCore.Http;
using System.ComponentModel.DataAnnotations;

namespace HomeFinish.Application.StoreProduct.DTOs
{
    public class UpdateStoreProductDto
    {
        [Required]
        public int StoreProductId { get; set; }

        // Product Information (Ì„ﬂ‰  ÕœÌÀÂ«)
        [MaxLength(200)]
        public string? ProductName { get; set; }

        [MaxLength(1000)]
        public string? Description { get; set; }

        [MaxLength(50)]
        public string? Color { get; set; }

        [Range(1, 5)]
        public int? Rating { get; set; }

        // Store-Specific Information
        [Required]
        [Range(0.01, double.MaxValue)]
        public decimal Price { get; set; }

        [Required]
        [Range(0, int.MaxValue)]
        public int Stock { get; set; }

        [Required]
        [Range(1, 365)]
        public int DeliveryTime { get; set; }

      
        public int? CategoryId { get; set; }
        public int? SubCategoryId { get; set; }

 
        public List<IFormFile>? NewImages { get; set; }

         
        public List<int>? ImageIdsToDelete { get; set; }
    }
}