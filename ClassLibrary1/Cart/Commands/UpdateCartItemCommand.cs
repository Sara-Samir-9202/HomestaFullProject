using MediatR;

namespace HomeFinish.Application.Cart.Commands
{
    public class UpdateCartItemCommand : IRequest<bool>
    {
        public string UserId { get; set; } = null!;
        public int CartItemId { get; set; }
        public int Quantity { get; set; }
    }
}



