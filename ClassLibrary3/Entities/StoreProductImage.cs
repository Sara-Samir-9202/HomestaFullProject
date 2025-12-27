using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace HomeFinish.Domain.Entities
{
    public class StoreProductImage
    {
        [Key]
        public int StoreProductImageId { get; set; }

        public string ImageUrl { get; set; } = string.Empty;
        public string FileName { get; set; } = string.Empty;

        [ForeignKey("StoreProduct")]
        public int StoreProductId { get; set; }

        public StoreProduct StoreProduct { get; set; } = null!;
    }
}