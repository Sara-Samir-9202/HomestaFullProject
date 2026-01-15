using HomeFinish.Application.Order.DTOs;
using MediatR;

namespace HomeFinish.Application.Order.Queries
{
    public class GetUserOrdersQuery : IRequest<List<UserOrdersResponseDto>>
    {
        public string UserId { get; set; }
        public GetUserOrdersQuery(string userId)
        {
            UserId = userId;
        }
    }
}
