namespace HomeFinish.Application.StoreProduct.DTOs
{
    public class CreateStoreProductDto
    {
        public int StoreId { get; set; }
        public int ProductId { get; set; }
        public decimal Price { get; set; }
        public int Stock { get; set; }
        public int DeliveryTime { get; set; }
    }
}