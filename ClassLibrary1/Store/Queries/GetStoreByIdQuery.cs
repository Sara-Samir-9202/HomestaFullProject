using HomeFinish.Application.Store.DTOs;
using MediatR;

namespace HomeFinish.Application.Store.Queries
{
    public class GetStoreByIdQuery : IRequest<StoreDetailsDto>
    {
       
        public int StoreId { get; set; }

        public GetStoreByIdQuery(int storeId)
        {
            StoreId = storeId;
        }
    }
}
