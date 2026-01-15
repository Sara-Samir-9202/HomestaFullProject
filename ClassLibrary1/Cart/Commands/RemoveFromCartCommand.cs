using MediatR;

namespace HomeFinish.Application.Cart.Commands
{
    public class RemoveFromCartCommand : IRequest<bool>
    {
        public string UserId { get; set; } = null!;
        public int CartItemId { get; set; }
    }
}