using System.ComponentModel.DataAnnotations;

namespace HomeFinish.Application.Cart.DTOs
{
    public class RemoveFromCartDto
    {
        [Required]
        public int CartItemId { get; set; }
    }
}

