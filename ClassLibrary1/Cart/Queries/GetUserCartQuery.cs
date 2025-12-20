using HomeFinish.Application.Cart.DTOs;
using MediatR;

namespace HomeFinish.Application.Cart.Queries
{
    public class GetUserCartQuery : IRequest<CartDto>
    {
    }
}
