using HomeFinish.Application.StoreLocation.DTOs;
using MediatR;

namespace HomeFinish.Application.StoreLocation.Queries
{
    public class GetAllStoreLocationsQuery:IRequest<IEnumerable<StoreLocationDto>>
    {
    }
}
