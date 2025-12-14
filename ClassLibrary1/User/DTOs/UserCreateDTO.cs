using Microsoft.AspNetCore.Http;
using HomeFinish.Domain.Entities;

namespace HomeFinish.Application.User.DTOs;

public class UserCreateDTO
{
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string PhoneNumber { get; set; } = string.Empty;
    public enGender Gender { get; set; }
    public DateOnly? Birthdate { get; set; }
    public string Country { get; set; } = string.Empty;
    public string ZipCode { get; set; } = string.Empty;
    public string Address { get; set; } = string.Empty;
    public IFormFile? ImageFile { get; set; }
}