using HomeFinish.Application.Cart.DTOs;

public class CartDto
{
    public int CartId { get; set; }
    public List<CartItemDto> Items { get; set; } = new();
    public decimal TotalPrice { get; set; }
    public int TotalItems { get; set; }

    public CartDto() { }

    public CartDto(HomeFinish.Domain.Entities.Cart cart)
    {
        CartId = cart.CartId;

        Items = cart.CartItems?.Select(ci => new CartItemDto(ci)).ToList() ?? new List<CartItemDto>();
    }

}
