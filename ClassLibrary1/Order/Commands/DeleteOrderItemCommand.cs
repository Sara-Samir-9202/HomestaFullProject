using MediatR;

namespace HomeFinish.Application.Order.Commands
{
    public class DeleteOrderItemCommand : IRequest<bool>
    {
        public int OrderItemId { get; set; }
    }
}
