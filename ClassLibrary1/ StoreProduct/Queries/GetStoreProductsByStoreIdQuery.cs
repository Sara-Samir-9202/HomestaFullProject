using HomeFinish.Application.StoreProduct.DTOs;
using MediatR;

namespace HomeFinish.Application.StoreProduct.Queries
{
    public class GetStoreProductsByStoreIdQuery : IRequest<IEnumerable<StoreProductDto>>
    {
        public int StoreId { get; set; }
    }
}