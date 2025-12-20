using HomeFinish.Domain.Entities;

namespace HomeFinish.Application.Product.DTOs
{
    public class ProductDTO 
    {
        public string Name { get; set; }
        public string Description { get; set; }
        public int SubCategoryId { get; set; }
        public string Color { get; set; }
        public decimal Price { get; set; }
        public int Rating { get; set; }

    }
}
