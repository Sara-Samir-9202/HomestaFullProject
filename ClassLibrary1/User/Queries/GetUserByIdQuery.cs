using MediatR;
using HomeFinish.Application.User.DTOs;

namespace HomeFinish.Application.User.Queries;

public class GetUserByIdQuery : IRequest<UserGetDTO?>
{
    public string Id { get; set; } = null!;
}