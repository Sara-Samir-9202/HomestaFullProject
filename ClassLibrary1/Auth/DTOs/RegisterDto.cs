using HomeFinish.Domain.Entities;

namespace HomeFinish.Application.Auth.DTOs
{
    public class RegisterDto
    {
        public string FirstName { get; set; } = null!;
        public string LastName { get; set; } = null!;
        public string Email { get; set; } = null!;
        public string Password { get; set; } = null!;
        public string Address { get; set; } = null!;
        public string Country { get; set; } = null!;
        public string ZipCode { get; set; } = null!;
        public enGender Gender { get; set; }
        public DateOnly Birthdate { get; set; }
    }
}
