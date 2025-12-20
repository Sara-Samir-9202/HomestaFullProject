namespace HomeFinish.Application.Cart.DTOs
{
    public class CartItemDto
    {
        public int CartItemId { get; set; }
        public int StoreProductId { get; set; }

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
                StoreProductId = cartItem.StoreProductId;
                ProductName = cartItem.StoreProduct?.Product?.Name ?? string.Empty;
                Price = cartItem.StoreProduct?.Price ?? 0m;
                Quantity = cartItem.Quantity;
            }
        }
    }
