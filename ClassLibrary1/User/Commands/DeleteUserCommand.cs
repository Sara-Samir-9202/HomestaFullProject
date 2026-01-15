using MediatR;

namespace HomeFinish.Application.User.Commands;

public class DeleteUserCommand : IRequest<bool>
{
    public string Id { get; set; } = null!;
}