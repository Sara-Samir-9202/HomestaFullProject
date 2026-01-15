using HomeFinish.Application.StoreLocation.DTOs;
using MediatR;

namespace HomeFinish.Application.StoreLocation.Queries
{
    public class GetStoreLocationByIdQuery:IRequest<StoreLocationDto>
    {
        public int LocationId { get; set; }
    }
}
