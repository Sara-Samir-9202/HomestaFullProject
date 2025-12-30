using HomeFinish.Domain.Entities;
using MediatR;

namespace HomeFinish.Application.Order.Commands
{
    public class CheckoutOrderCommand : IRequest<bool>
    {
        public int OrderId { get; set; }
        public string UserId { get; set; } = null!;
        public paymentMethod PaymentMethod { get; set; }
    }
}
