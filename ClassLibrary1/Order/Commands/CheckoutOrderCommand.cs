using HomeFinish.Application.Order.DTOs;
using HomeFinish.Domain.Entities;
using MediatR;

namespace HomeFinish.Application.Order.Commands
{
    public class CheckoutOrderCommand : IRequest<OrderDetailsResponseDto>
    {
        public int OrderId { get; set; }
        public string UserId { get; set; } 
        public paymentMethod PaymentMethod { get; set; }
    }
}
