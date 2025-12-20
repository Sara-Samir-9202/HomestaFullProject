using MediatR;

namespace HomeFinish.Application.Cart.Queries
{
    public class GetCartTotalPriceQuery : IRequest<decimal>
    {
    }
}
