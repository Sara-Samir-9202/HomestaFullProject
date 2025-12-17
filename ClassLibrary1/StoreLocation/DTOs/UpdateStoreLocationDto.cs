using System.ComponentModel.DataAnnotations;

namespace HomeFinish.Application.StoreLocation.DTOs
{
    public class UpdateStoreLocationDto
    {
        [Required]
        public int StoreId { get; set; }
        [Required]
        [StringLength(50)]
        public string Country { get; set; }
        [Required]
        [StringLength(50)]
        public string City { get; set; }
        [Required]
        [StringLength(100)]
        public string Street { get; set; }
    }
}
