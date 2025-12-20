using System.ComponentModel.DataAnnotations;

namespace HomeFinish.Application.Cart.DTOs
{
    public class UpdateCartItemDto
    {
        [Required]
        public int CartItemId { get; set; }

        [Required]
        [Range(1, 1000)]
        public int Quantity { get; set; }
    }
}
