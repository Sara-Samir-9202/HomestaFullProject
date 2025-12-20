namespace HomeFinish.Application.StoreProduct.DTOs
{
    public class StoreProductDto
    {
        public int StoreProductId { get; set; }
        public int StoreId { get; set; }
        public string StoreName { get; set; }
        public int ProductId { get; set; }
        public string ProductName { get; set; }
        public decimal Price { get; set; }
        public int Stock { get; set; }
        public int DeliveryTime { get; set; }
    }
}