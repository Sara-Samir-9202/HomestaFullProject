using HomeFinish.Application.Product.DTOs;

namespace HomeFinish.Application.Store.DTOs
{
    public class StoreDetailsDto
    {
        public int StoreId { get; set; }
        public string? Name { get; set; }
        public string? Phone { get; set; }
        public string? Email { get; set; }
        public string? Address { get; set; }
        public string? WorkingHours { get; set; }
        public bool HasWhatsapp { get; set; }
        public bool HasSms { get; set; }
        public string? SellerId { get; set; }
        public string? SellerName { get; set; }
        public int TotalProducts { get; set; }
        public List<ProductDTO>? Products { get; set; }
    }
}