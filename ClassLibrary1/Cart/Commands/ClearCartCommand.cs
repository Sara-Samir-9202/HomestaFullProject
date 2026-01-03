using MediatR;

namespace HomeFinish.Application.Cart.Commands
{
    public class ClearCartCommand : IRequest<bool>
    {
        public string UserId { get; set; } = null!;
    }
}
