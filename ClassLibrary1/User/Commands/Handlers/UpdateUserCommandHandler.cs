using MediatR;
using System.IO;
using HomeFinish.Infrastructure.Repositories;
using HomeFinish.Domain.Shared.Repositories;
using HomeFinish.Domain.Entities;
using HomeFinish.Application.User.DTOs;
using HomeFinish.Application.User.Queries;
using Microsoft.AspNetCore.Http;

using HomeFinish.Application.User.Commands;

namespace HomeFinish.Application.User.Commands.Handlers;

public class UpdateUserCommandHandler : IRequestHandler<UpdateUserCommand, UserGetDTO>
{
    private readonly IUserRepository _userRepository;

    public UpdateUserCommandHandler(IUserRepository userRepository)
    {
        _userRepository = userRepository;
    }

    public async Task<UserGetDTO> Handle(UpdateUserCommand request, CancellationToken ct)
    {
        var existing = await _userRepository.GetByIdAsync(request.Id);
        if (existing == null) throw new KeyNotFoundException("User not found");

        if (!string.IsNullOrEmpty(request.Dto.FirstName)) existing.FirstName = request.Dto.FirstName;
        if (!string.IsNullOrEmpty(request.Dto.LastName)) existing.LastName = request.Dto.LastName;
        if (!string.IsNullOrEmpty(request.Dto.Email))
        {
            existing.Email = request.Dto.Email;
            existing.UserName = request.Dto.Email;
        }
        if (!string.IsNullOrEmpty(request.Dto.PhoneNumber)) existing.PhoneNumber = request.Dto.PhoneNumber;
        if (request.Dto.Gender.HasValue) existing.Gender = request.Dto.Gender.Value;
        if (request.Dto.Birthdate.HasValue) existing.Birthdate = request.Dto.Birthdate.Value;
        if (!string.IsNullOrEmpty(request.Dto.Country)) existing.Country = request.Dto.Country;
        if (!string.IsNullOrEmpty(request.Dto.ZipCode)) existing.ZipCode = request.Dto.ZipCode;
        if (!string.IsNullOrEmpty(request.Dto.Address)) existing.Address = request.Dto.Address;

        if (request.Dto.ImageFile is not null)
        {
            existing.ImageUrl = await SaveFileAsync(request.Dto.ImageFile, request.WebRootPath, "users");
        }

        var updated = await _userRepository.UpdateAsync(existing);
        return ToDto(updated);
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