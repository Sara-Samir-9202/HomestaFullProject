using HomeFinish.Application.Store.DTOs;
using MediatR;

namespace HomeFinish.Application.Store.Queries
{
    public class GetAllStoresQuery : IRequest<List<StoreListDto>>
    {
    }
}
