using HomeFinish.Application.StoreProduct.DTOs;
using MediatR;

namespace HomeFinish.Application.StoreProduct.Queries
{
    public class GetStoresByProductIdQuery : IRequest<IEnumerable<StoreProductDto>>
    {
        public int ProductId { get; set; }
    }
}