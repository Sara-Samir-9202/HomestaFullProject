using HomeFinish.Application.Order.DTOs;
using MediatR;

namespace HomeFinish.Application.Order.Queries
{
    public class GetAllOrdersQuery : IRequest<List<OrderResponseDto>>
    {
    }
}
