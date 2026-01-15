using MediatR;

namespace HomeFinish.Application.Order.Commands
{
    public class UpdateOrderItemQuantityCommand : IRequest<bool>
    {
        public int OrderItemId { get; set; }
        public int Quantity { get; set; }
    }
}
