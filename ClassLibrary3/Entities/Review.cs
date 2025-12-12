using System.ComponentModel.DataAnnotations.Schema;

namespace HomeFinish.Domain.Entities
{
    public class Review
    {
        public int ReviewId { get; set; }
        public string Comment { get; set; } = string.Empty;
        public int Rating { get; set; }
        public DateTime ReviewDate { get; set; }
        [ForeignKey("User")]
        public string UserId { get; set; } = string.Empty;
        public User? User { get; set; }
        [ForeignKey("Product")]
        public int ProductId { get; set; }
        public Product? Product { get; set; }
        [ForeignKey("Store")]
        public int StoreId { get; set; }
        public Store? Store { get; set; } 

    }
}
