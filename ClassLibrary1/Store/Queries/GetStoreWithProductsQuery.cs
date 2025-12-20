using HomeFinish.Application.Store.DTOs;
using MediatR;

namespace HomeFinish.Application.Store.Queries
{
    public class GetStoreWithProductsQuery : IRequest<StoreDetailsDto>
    {
        public int StoreId { get; set; }

        public GetStoreWithProductsQuery(int storeId)
        {
            StoreId = storeId;
        }
    }
}

