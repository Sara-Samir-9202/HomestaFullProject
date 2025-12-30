using HomeFinish.Application.Store.DTOs;
using HomeFinish.Application.Store.Queries;
using HomeFinish.Domain.Shared.Repositories;
using MediatR;

namespace HomeFinish.Application.Store.Handlers
{
    public class SearchStoresQueryHandler : IRequestHandler<SearchStoresQuery, List<StoreListDto>>
    {
        private readonly IStoreRepository _storeRepository;

        public SearchStoresQueryHandler(IStoreRepository storeRepository)
        {
            _storeRepository = storeRepository;
        }

        public async Task<List<StoreListDto>> Handle(SearchStoresQuery request, CancellationToken cancellationToken)
        {
            var stores = await _storeRepository.GetAllAsync();

            if (!string.IsNullOrEmpty(request.SearchTerm))
            {
                stores = stores.Where(s =>
                    s.Name.Contains(request.SearchTerm) ||
                    s.Phone.Contains(request.SearchTerm) ||
                    (s.Address != null && s.Address.Contains(request.SearchTerm))
                ).ToList();
            }

            return stores.Select(s => new StoreListDto
            {
                StoreId = s.StoreId,
                Name = s.Name,
                Phone = s.Phone,
                Email = s.Email,
                Address = s.Address,
                WorkingHours = s.WorkingHours
            }).ToList();
        }
    }
}
