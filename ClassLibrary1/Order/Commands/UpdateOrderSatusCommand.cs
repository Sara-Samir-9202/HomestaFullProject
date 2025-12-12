using HomeFinish.Domain.Entities;
using MediatR;

namespace HomeFinish.Application.Order.Commands
{
    public class UpdateOrderSatusCommand : IRequest<bool>
    {
        public int OrderId { get; set; }
        public OrderStatus Status { get; set; }
    }
}
