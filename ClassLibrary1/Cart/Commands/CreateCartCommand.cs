using HomeFinish.Application.Cart.DTOs;
using MediatR;

namespace HomeFinish.Application.Cart.Commands
{
    public class CreateCartCommand : IRequest<CartDto>
    {
        public string UserId { get; set; } = null!;
    }
}
