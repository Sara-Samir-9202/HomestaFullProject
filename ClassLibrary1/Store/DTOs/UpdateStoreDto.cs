using System.ComponentModel.DataAnnotations;

namespace HomeFinish.Application.Store.DTOs
{
    public class UpdateStoreDto
    {
        [Required]
        public int StoreId { get; set; }

        [Required]
        [StringLength(100, MinimumLength = 3)]
        public string? Name { get; set; }

        [Required]
        [StringLength(20)]
        [Phone]
        public string? Phone { get; set; }
    }
}

