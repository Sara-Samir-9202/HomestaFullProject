using HomeFinish.Application.Order.DTOs;
using MediatR;

namespace HomeFinish.Application.Order.Queries
{
    public class GetOrdersByStoreIdQuery: IRequest<List<OrderResponseDto>>
    {
        public int StoreId { get; }

        public GetOrdersByStoreIdQuery(int storeId)
        {
            StoreId = storeId;
        }
    }
}
