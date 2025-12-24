using HomeFinish.Application.StoreProduct.DTOs;
using MediatR;

namespace HomeFinish.Application.StoreProduct.Queries
{
    public class GetStoreProductsByStoreIdQuery : IRequest<IEnumerable<StoreProductDto>>
    {
        public GetStoreProductsByStoreIdQuery(int storeId)
        {
            StoreId = storeId;
        }

        public int StoreId { get; }
    }
}
