using MediatR;

namespace HomeFinish.Application.Order.Commands
{
    public class DeleteOrderCommand: IRequest<bool>
    {
        public int OrderId { get; set; }
    }
}
