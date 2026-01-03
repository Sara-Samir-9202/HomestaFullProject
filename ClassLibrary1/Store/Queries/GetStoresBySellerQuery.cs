using HomeFinish.Application.Store.DTOs;
using MediatR;

namespace HomeFinish.Application.Store.Queries
{
    public class GetStoresBySellerQuery : IRequest<List<StoreListDto>>
    {
        public string? SellerId { get; set; }

        public GetStoresBySellerQuery(string sellerId)
        {
            SellerId = sellerId;
        }
    }
}