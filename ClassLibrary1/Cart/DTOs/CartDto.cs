using HomeFinish.Application.Cart.DTOs;
namespace HomeFinish.Application.Cart.DTOs
{
    public class CartDto
{
    public int CartId { get; set; }
    public string UserId { get; set; } = string.Empty;
    public List<CartItemDto> CartItems { get; set; } = new();
    public int TotalItems => CartItems.Sum(ci => ci.Quantity);
    public decimal SubTotal => CartItems.Sum(ci => ci.FinalPrice * ci.Quantity);
    public decimal Shipping { get; set; } = 0;
    public decimal Tax { get; set; } = 0;
    public decimal TotalPrice => SubTotal + Shipping + Tax;
    public DateTime CreatedAt { get; set; }
    public bool IsEmpty => !CartItems.Any();
}

}
