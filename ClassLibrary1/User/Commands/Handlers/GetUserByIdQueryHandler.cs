using HomeFinish.Application.User.Queries;
using MediatR;
using HomeFinish.Infrastructure.Repositories;
using HomeFinish.Domain.Shared.Repositories;
using HomeFinish.Domain.Entities;
using HomeFinish.Application.User.DTOs;
using HomeFinish.Application.User.Queries;

namespace HomeFinish.Application.User.Commands.Handlers;

public class GetUserByIdQueryHandler : IRequestHandler<GetUserByIdQuery, UserGetDTO?>
{
    private readonly IUserRepository _userRepository;

    public GetUserByIdQueryHandler(IUserRepository userRepository)
    {
        _userRepository = userRepository;
    }

    public async Task<UserGetDTO?> Handle(GetUserByIdQuery request, CancellationToken ct)
    {
        var user = await _userRepository.GetByIdAsync(request.Id);
        if (user == null) return null;

        return new UserGetDTO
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
}