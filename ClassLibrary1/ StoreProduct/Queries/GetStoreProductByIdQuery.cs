using HomeFinish.Application.StoreProduct.DTOs;
using MediatR;

namespace HomeFinish.Application.StoreProduct.Queries
{
    public class GetStoreProductByIdQuery : IRequest<StoreProductDto>
    {
        public int StoreProductId { get; set; }
    }
}