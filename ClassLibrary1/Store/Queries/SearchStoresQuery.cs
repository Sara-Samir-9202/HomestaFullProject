using HomeFinish.Application.Store.DTOs;
using MediatR;

namespace HomeFinish.Application.Store.Queries
{
    public class SearchStoresQuery : IRequest<List<StoreListDto>>
    {
        public string? SearchTerm { get; set; }

        public SearchStoresQuery(string? searchTerm)
        {
            SearchTerm = searchTerm;
        }
    }
}