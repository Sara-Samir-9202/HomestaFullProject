using MediatR;

namespace HomeFinish.Application.Cart.Commands
{
    public class RemoveFromCartCommand : IRequest<bool>
    {
        public int CartItemId { get; }

        public RemoveFromCartCommand(int cartItemId)
        {
            CartItemId = cartItemId;
        }
    }
}

