using HomeFinish.Domain.Entities;
using MediatR;

namespace HomeFinish.Application.Order.Commands
{
    public class CreateOrderCommand : IRequest<int>
    {
        public string UserId { get; set; }
        public paymentMethod PaymentMethod { get; set; }
    }
}
