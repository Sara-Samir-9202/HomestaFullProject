using HomeFinish.Application.User.Commands;
using MediatR;
using HomeFinish.Infrastructure.Repositories;
using HomeFinish.Domain.Shared.Repositories;

namespace HomeFinish.Application.User.Commands.Handlers;

public class DeleteUserCommandHandler : IRequestHandler<DeleteUserCommand, bool>
{
    private readonly IUserRepository _userRepository;

    public DeleteUserCommandHandler(IUserRepository userRepository)
    {
        _userRepository = userRepository;
    }

    public async Task<bool> Handle(DeleteUserCommand request, CancellationToken ct)
    {
        return await _userRepository.DeleteAsync(request.Id);
    }
}