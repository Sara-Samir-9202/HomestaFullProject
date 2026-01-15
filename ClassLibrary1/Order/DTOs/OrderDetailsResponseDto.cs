using HomeFinish.Domain.Entities;

namespace HomeFinish.Application.Order.DTOs
{
    public class OrderDetailsResponseDto
    {
        public int OrderId { get; set; }
        public DateTime OrderDate { get; set; }
        public string OrderDateFormatted => OrderDate.ToString("dd/MM/yyyy HH:mm");
        public OrderStatus Status { get; set; } 
        public paymentMethod PaymentMethod { get; set; }
        public string? Address { get; set; }
        public string? City { get; set; }
        public string? Country { get; set; }
        public string? Phone { get; set; }
        public string? ZipCode { get; set; }
        public string? FirstName { get; set; }
        public string? LastName { get; set; }
        public string? Email { get; set; }
        public List<OrderItemDetailResponse> Items { get; set; }
        // Summary calculations
        public decimal OrderSubtotal => Items.Sum(i => i.Subtotal);      // Sum of all original prices
        public decimal OrderDiscount => Items.Sum(i => i.TotalDiscount); // Total discount applied
        public decimal OrderTotal => Items.Sum(i => i.Total);            // Final amount to pay

        // This should match Order.TotalPrice in database
        public decimal DatabaseTotal { get; set; }
    }
    public class OrderItemDetailResponse
    {
        public int OrderItemId { get; set; }
        public int Quantity { get; set; }
        public decimal OriginalUnitPrice { get; set; }  // $100
        public int DiscountPercentage { get; set; }     // 10%
        public decimal DiscountAmountPerUnit => OriginalUnitPrice * DiscountPercentage / 100; // $10
        public decimal FinalUnitPrice { get; set; }     // $90

        public decimal Subtotal => OriginalUnitPrice * Quantity;           // $100 × 2 = $200
        public decimal TotalDiscount => DiscountAmountPerUnit * Quantity; // $10 × 2 = $20
        public decimal Total => FinalUnitPrice * Quantity;                // $90 × 2 = $180
        public string ProductName { get; set; } 
        public int ProductId { get; set; } 
        public string ProductColor { get; set; } 
    }
}
