using HomeFinish.Application.Order.DTOs;
using MediatR;

namespace HomeFinish.Application.Order.Queries
{
    public class GetOrderDetailsQuery : IRequest<OrderDetailsResponseDto>
    {
        public int OrderId { get; set; }
        public string UserId { get; set; }
        public GetOrderDetailsQuery(int orderId, string userId)
        {
            OrderId = orderId;
            UserId = userId;
        }
    }
}
