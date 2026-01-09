using HomeFinish.Domain.Entities;

namespace HomeFinish.Application.Order.DTOs
{
    public class OrderResponseDto
    {
        public int OrderId { get; set; }
        public DateTime OrderDate { get; set; }
        public OrderStatus Status { get; set; }
        public decimal TotalPrice { get; set; }
        public paymentMethod PaymentMethod { get; set; }
        public string? Phone { get; set; }
        public string? Address { get; set; }
        public string? City { get; set; }
        public string? Country { get; set; }
        public string? ZipCode { get; set; }
        public string? FirstName { get; set; }
        public string? LastName { get; set; }
        public string? Email { get; set; }
        public List<OrderItemResponseDto> Items { get; set; }
            = new();
    }
    public class OrderItemResponseDto
    {
        public int ProductId { get; set; }
        public string ProductName { get; set; }
        public decimal OriginalUnitPrice { get; set; }  // $100
        public int DiscountPercentage { get; set; }     // 10%
        public decimal DiscountAmountPerUnit => OriginalUnitPrice * DiscountPercentage / 100;//$10
        public decimal FinalUnitPrice { get; set; }     // $90

        public decimal Subtotal => OriginalUnitPrice * Quantity;           // $100 × 2 = $200
        public decimal TotalDiscount => DiscountAmountPerUnit * Quantity; // $10 × 2 = $20
        public decimal Total => FinalUnitPrice * Quantity;                // $90 × 2 = $180
        public int Quantity { get; set; }
        public int StoreId { get; set; }
        public string ProductColor { get; set; }
        public string StoreName { get; set; }
    }

}
