using Microsoft.AspNetCore.Http;
using HomeFinish.Domain.Entities;

namespace HomeFinish.Application.User.DTOs;

public class UserUpdateDTO
{
    public string? FirstName { get; set; }
    public string? LastName { get; set; }
    public string? Email { get; set; }
    public string? PhoneNumber { get; set; }
    public enGender? Gender { get; set; }
    public DateOnly? Birthdate { get; set; }
    public string? Country { get; set; }
    public string? ZipCode { get; set; }
    public string? Address { get; set; }
    public IFormFile? ImageFile { get; set; }
}