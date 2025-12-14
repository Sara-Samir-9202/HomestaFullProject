using MediatR;
using HomeFinish.Infrastructure.Repositories;
using HomeFinish.Domain.Shared.Repositories;
using HomeFinish.Domain.Entities;
using HomeFinish.Application.User.DTOs;
using HomeFinish.Application.User.Queries;

namespace HomeFinish.Application.User.Commands.Handlers;

public class GetAllUsersQueryHandler : IRequestHandler<GetAllUsersQuery, List<UserGetDTO>>
{
    private readonly IUserRepository _userRepository;

    public GetAllUsersQueryHandler(IUserRepository userRepository)
    {
        _userRepository = userRepository;
    }

    public async Task<List<UserGetDTO>> Handle(GetAllUsersQuery request, CancellationToken ct)
    {
        var users = await _userRepository.GetAllAsync();
        return users.Select(u => new UserGetDTO
        {
            Id = u.Id,
            FirstName = u.FirstName,
            LastName = u.LastName,
            Email = u.Email,
            PhoneNumber = u.PhoneNumber,
            Gender = u.Gender,
            Birthdate = u.Birthdate,
            Country = u.Country,
            ZipCode = u.ZipCode,
            Address = u.Address,
            ImageUrl = u.ImageUrl
        }).ToList();
    }
}