using HomeFinish.Domain.Entities;
using System.ComponentModel.DataAnnotations;

namespace HomeFinish.Application.Auth.DTOs
{
    public class RegisterDto
    {
        [Required(ErrorMessage = "the username is required")]
        [StringLength(50, ErrorMessage = "the user name couldn't be more than 50 letters")]
        public string FirstName { get; set; } = null!;
        [Required(ErrorMessage = "the last name is required")]
        [StringLength(50,ErrorMessage = "the last name couldn't be more than 50 letters")]
        public string LastName { get; set; } = null!;
        [Required(ErrorMessage = "the email is required")]
        [EmailAddress(ErrorMessage = "the email is not valid")]
        public string Email { get; set; } = null!;
        [Required(ErrorMessage = "the password is required")]
        [DataType(DataType.Password)]
        [StringLength(50, MinimumLength = 6, ErrorMessage = "the password must be at least 6 characters long")]
        public string Password { get; set; } = null!;
        public List<RolesOfUserDto>? Roles { get; set; }

        public bool AgreeTerms { get; set; }

        //public string Address { get; set; } = null!;
        //public string Country { get; set; } = null!;
        //public string ZipCode { get; set; } = null!;
        //public enGender Gender { get; set; }
        //public DateOnly Birthdate { get; set; }
    }
}
