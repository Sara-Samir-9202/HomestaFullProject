namespace HomeFinish.Application.Cart.DTOs
{
    public class CartItemDto
    {
          public int CartItemId { get; set; }
          public int ProductId { get; set; }
          public string ProductName { get; set; } = string.Empty;
          public List<string> ProductColors { get; set; } = new();
          public decimal UnitPrice { get; set; }
          public int Quantity { get; set; }
          public decimal TotalPrice => UnitPrice * Quantity;
          public string CategoryName { get; set; } = string.Empty;
          public decimal? ProductDiscount { get; set; }
          public decimal FinalPrice => UnitPrice - (UnitPrice * (ProductDiscount ?? 0) / 100);
    }
}