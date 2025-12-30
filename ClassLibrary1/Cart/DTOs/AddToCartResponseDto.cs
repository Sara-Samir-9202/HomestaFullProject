using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HomeFinish.Application.Cart.DTOs
{
    public class AddToCartResponseDto
    {
        public bool Success { get; set; }
        public string Message { get; set; } = string.Empty;
        public int CartItemId { get; set; }
        public int TotalItems { get; set; }
    }
}
