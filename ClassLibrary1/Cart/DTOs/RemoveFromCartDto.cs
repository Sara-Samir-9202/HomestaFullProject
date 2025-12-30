using System.ComponentModel.DataAnnotations;

namespace HomeFinish.Application.Cart.DTOs
{
    public class RemoveFromCartDto
    {
        [Required(ErrorMessage = "Cart Item ID is required")]
        public int CartItemId { get; set; }
    }
}

