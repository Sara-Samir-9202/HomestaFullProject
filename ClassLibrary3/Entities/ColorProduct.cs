namespace HomeFinish.Domain.Entities
{
    public class ColorProduct
    {
        public int Id { get; set; }

        public string Color { get; set; } = string.Empty;

        public int ProductId { get; set; }
        public Product Product { get; set; }
    }
}

