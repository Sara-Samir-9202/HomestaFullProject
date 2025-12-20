using System.ComponentModel.DataAnnotations;

namespace HomeFinish.Application.Cart.DTOs
{
    public class AddToCartDto
    {
        [Required]
        [Range(1, int.MaxValue)]
        public int StoreProductId { get; set; }

        [Required]
        [Range(1, 1000)]
        public int Quantity { get; set; } = 1;
    }
}
