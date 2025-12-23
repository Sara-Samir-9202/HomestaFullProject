namespace HomeFinish.Application.Cart.DTOs
{
    public class CartItemDto
    {
        public int CartItemId { get; set; }
        public int ProductId { get; set; }

        public string? ProductName { get; set; }
     
        public string? StoreName { get; set; }

        public decimal Price { get; set; }
        public int Quantity { get; set; }

        public decimal TotalPrice => Price * Quantity;

        public string? ProductImage { get; set; }
        public int AvailableStock { get; set; }


           

            public CartItemDto() { }

            public CartItemDto(Domain.Entities.CartItem cartItem)
            {
                CartItemId = cartItem.CartItemId;
                ProductId = cartItem.ProductId;
                ProductName = cartItem.Product?.Name ?? string.Empty;
                Price = cartItem.Product?.Price ?? 0m;
                Quantity = cartItem.Quantity;
            }
        }
    }
