namespace HomeFinish.Domain.Entities
{
    public class OrderItem
    {
        public int OrderItemId { get; set; }
        public int Quantity { get; set; }
        public decimal UnitPrice { get; set; }

        public int OrderId { get; set; }
        public Order Order { get; set; }
        public int StoreProductId { get; set; }
        //fk
        public StoreProduct Product { get; set; }

    }
}