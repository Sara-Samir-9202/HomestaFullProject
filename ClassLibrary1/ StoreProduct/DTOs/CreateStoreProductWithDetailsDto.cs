using Microsoft.AspNetCore.Http;
using System.ComponentModel.DataAnnotations;

namespace HomeFinish.Application.StoreProduct.DTOs
{
    public class CreateStoreProductWithDetailsDto
    {
        // Store Information
        [Required]
        public int StoreId { get; set; }

        [Required]
        public int ProductId { get; set; }

        // Product Basic Information
        [Required]
        [MaxLength(200)]
        public string ProductName { get; set; } = string.Empty;

        [Required]
        [MaxLength(1000)]
        public string Description { get; set; } = string.Empty;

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

        // Category
        [Required]
        public int CategoryId { get; set; }

        [Required]
        public int SubCategoryId { get; set; }

        // Product Details
        [MaxLength(50)]
        public string? Color { get; set; }

        [Range(1, 5)]
        public int? Rating { get; set; }

        // Images
        public List<IFormFile> Images { get; set; } = new List<IFormFile>();
    }
}