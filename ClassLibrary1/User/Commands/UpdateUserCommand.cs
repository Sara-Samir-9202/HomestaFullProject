using System;
using System.Collections.Generic;
using MediatR;
using HomeFinish.Application.User.DTOs;

namespace HomeFinish.Application.User.Commands;

public class UpdateUserCommand : IRequest<UserGetDTO>
{
    public string Id { get; set; } = null!;
    public UserUpdateDTO Dto { get; set; } = null!;
    public string WebRootPath { get; set; } = null!;
}