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

        [EmailAddress]
        [StringLength(100)]
        public string? Email { get; set; }

        [StringLength(200)]
        public string? Address { get; set; }

        [StringLength(100)]
        public string? WorkingHours { get; set; }

        public bool HasWhatsapp { get; set; }

        public bool HasSms { get; set; }
    }
}

