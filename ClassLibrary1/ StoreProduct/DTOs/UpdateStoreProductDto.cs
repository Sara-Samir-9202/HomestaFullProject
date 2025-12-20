namespace HomeFinish.Application.StoreProduct.DTOs
{
    public class UpdateStoreProductDto
    {
        public int StoreProductId { get; set; }
        public decimal Price { get; set; }
        public int Stock { get; set; }
        public int DeliveryTime { get; set; }
    }
}