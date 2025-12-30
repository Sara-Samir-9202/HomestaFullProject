using System.ComponentModel.DataAnnotations;

namespace HomeFinish.Application.Store.DTOs
{
    public class CreateStoreDto
    {
        [Required]
        [MaxLength(100)]
        public string Name { get; set; } = null!;

        [Required]
        [MaxLength(20)]
        public string Phone { get; set; } = null!;

        [MaxLength(100)]
        public string? Email { get; set; }

        [MaxLength(200)]
        public string? Address { get; set; }

        [MaxLength(100)]
        public string? WorkingHours { get; set; }

        public bool HasWhatsapp { get; set; }
        public bool HasSms { get; set; }
    }
}
