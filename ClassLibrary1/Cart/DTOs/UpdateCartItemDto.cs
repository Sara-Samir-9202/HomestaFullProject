using System.ComponentModel.DataAnnotations;

namespace HomeFinish.Application.Cart.DTOs
{
    public class UpdateCartItemDto
    {

        [Required(ErrorMessage = "Cart Item ID is required")]
        public int CartItemId { get; set; }

        [Required(ErrorMessage = "Quantity is required")]
        [Range(1, 100, ErrorMessage = "Quantity must be between 1 and 100")]
        public int Quantity { get; set; }
    }
}
