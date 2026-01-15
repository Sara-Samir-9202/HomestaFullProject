using MediatR;
using HomeFinish.Application.User.DTOs;

namespace HomeFinish.Application.User.Queries;

public class GetAllUsersQuery : IRequest<List<UserGetDTO>>
{
}