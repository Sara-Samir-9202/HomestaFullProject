using HomeFinish.Domain.Entities;

namespace HomeFinish.Application.Order.DTOs
{
    public class OrderDetailsResponseDto
    {
        public int OrderId { get; set; }
        public DateTime OrderDate { get; set; }
        public string OrderDateFormatted => OrderDate.ToString("dd/MM/yyyy HH:mm");
        public OrderStatus Status { get; set; }
        public decimal TotalPrice { get; set; } 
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
    }
    public class OrderItemDetailResponse
    {
        public int OrderItemId { get; set; }
        public int Quantity { get; set; }
        public decimal UnitPrice { get; set; }
        public decimal SubTotal { get; set; }  // Quantity * UnitPrice
        public string ProductName { get; set; } 
        public string ProductColor { get; set; } 
    }
}
