using MediatR;

namespace HomeFinish.Application.Cart.Commands
{
    public class UpdateCartItemCommand : IRequest<bool>
    {
        public int CartItemId { get; }
        public int Quantity { get; }

        public UpdateCartItemCommand(int cartItemId, int quantity)
        {
            CartItemId = cartItemId;
            Quantity = quantity;
        }
    }
}
