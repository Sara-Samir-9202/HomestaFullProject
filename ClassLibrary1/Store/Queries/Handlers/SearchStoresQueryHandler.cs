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

        /*   public async Task<List<StoreListDto>> Handle(SearchStoresQuery request, CancellationToken cancellationToken)
           {
               var stores = await _storeRepository.GetAllAsync();

               var filteredStores = stores
                   .Where(s => s.Name.Contains(request.SearchTerm, StringComparison.OrdinalIgnoreCase) ||
                              s.Phone.Contains(request.SearchTerm))
                   .ToList();

               return filteredStores.Select(s => new StoreListDto
               {
                   StoreId = s.StoreId,
                   Name = s.Name,
                   Phone = s.Phone
               }).ToList();
           }*/


        public async Task<List<StoreListDto>> Handle(SearchStoresQuery request, CancellationToken cancellationToken)
        {
            // جلب كل المتاجر
            var stores = await _storeRepository.GetAllAsync();

            // فلترة المتاجر مع التعامل مع أي قيم null
            var filteredStores = stores
                .Where(s => s != null &&
                            ((s.Name?.Contains(request.SearchTerm, StringComparison.OrdinalIgnoreCase) ?? false) ||
                             (s.Phone?.Contains(request.SearchTerm) ?? false)))
                .ToList();

            // تحويل المتاجر إلى DTO مع التعامل مع null
            return filteredStores
                .Select(s => new StoreListDto
                {
                    StoreId = s.StoreId,
                    Name = s.Name ?? string.Empty,
                    Phone = s.Phone ?? string.Empty
                })
                .ToList();
        }

    }
}

