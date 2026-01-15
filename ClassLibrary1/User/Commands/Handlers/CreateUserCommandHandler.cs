using MediatR;
using System.IO;
using HomeFinish.Infrastructure.Repositories;
using HomeFinish.Domain.Entities;
using HomeFinish.Application.User.DTOs;
using Microsoft.AspNetCore.Http;
using HomeFinish.Application.User.Commands;
using HomeFinish.Domain.Shared.Repositories;
using Microsoft.AspNetCore.Identity;

namespace HomeFinish.Application.User.Commands.Handlers;

public class CreateUserCommandHandler : IRequestHandler<CreateUserCommand, UserGetDTO>
{
    private readonly IUserRepository _userRepository;

    public CreateUserCommandHandler(IUserRepository userRepository)
    {
        _userRepository = userRepository;
    }

    public async Task<UserGetDTO> Handle(CreateUserCommand request, CancellationToken ct)
    {
        string? imageUrl = null;
        if (request.Dto.ImageFile is not null)
        {
            imageUrl = await SaveFileAsync(request.Dto.ImageFile, request.WebRootPath, "users");
        }

        var user = new HomeFinish.Domain.Entities.User
        {
            FirstName = request.Dto.FirstName,
            LastName = request.Dto.LastName,
            Email = request.Dto.Email,
            UserName = request.Dto.Email,
            PhoneNumber = request.Dto.PhoneNumber,
            Gender = request.Dto.Gender,
            Birthdate = request.Dto.Birthdate ?? default,
            Country = request.Dto.Country,
            ZipCode = request.Dto.ZipCode,
            Address = request.Dto.Address,
            ImageUrl = imageUrl
        };

        var created = await _userRepository.AddAsync(user);
        return ToDto(created);
    }

    private static async Task<string> SaveFileAsync(IFormFile file, string webRootPath, string folder)
    {
        var uploadsFolder = Path.Combine(webRootPath, "uploads", folder);
        Directory.CreateDirectory(uploadsFolder);

        var fileName = Guid.NewGuid().ToString() + Path.GetExtension(file.FileName);
        var filePath = Path.Combine(uploadsFolder, fileName);

        using var stream = new FileStream(filePath, FileMode.Create);
        await file.CopyToAsync(stream);

        return $"/uploads/{folder}/{fileName}";
    }

    private static UserGetDTO ToDto(HomeFinish.Domain.Entities.User user) => new()
    {
        Id = user.Id,
        FirstName = user.FirstName,
        LastName = user.LastName,
        Email = user.Email,
        PhoneNumber = user.PhoneNumber,
        Gender = user.Gender,
        Birthdate = user.Birthdate,
        Country = user.Country,
        ZipCode = user.ZipCode,
        Address = user.Address,
        ImageUrl = user.ImageUrl
    };
}
