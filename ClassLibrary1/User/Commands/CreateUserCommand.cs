using MediatR;
using HomeFinish.Application.User.DTOs;

namespace HomeFinish.Application.User.Commands;

public class CreateUserCommand : IRequest<UserGetDTO>
{
    public UserCreateDTO Dto { get; set; } = null!;
    public string WebRootPath { get; set; } = null!; 
}