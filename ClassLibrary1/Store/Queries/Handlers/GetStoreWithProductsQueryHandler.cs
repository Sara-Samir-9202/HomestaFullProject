using HomeFinish.Application.Product.DTOs;
using HomeFinish.Application.Store.DTOs;
using HomeFinish.Application.Store.Queries;
using HomeFinish.Domain.Shared.Repositories;
using MediatR;

namespace HomeFinish.Application.Store.Handlers
{
    public class GetStoreWithProductsQueryHandler : IRequestHandler<GetStoreWithProductsQuery, StoreDetailsDto?>
    {
        private readonly IStoreRepository _storeRepository;

        public GetStoreWithProductsQueryHandler(IStoreRepository storeRepository)
        {
            _storeRepository = storeRepository;
        }

        public async Task<StoreDetailsDto?> Handle(GetStoreWithProductsQuery request, CancellationToken cancellationToken)
        {
            var store = await _storeRepository.GetStoreWithProducts(request.StoreId);

            if (store == null)
                return null;

            return new StoreDetailsDto
            {
                StoreId = store.StoreId,
                Name = store.Name,
                Phone = store.Phone,
                //TotalProducts = store.StoreProducts?.Count ?? 0,
                TotalLocations = store.StoreLocations?.Count ?? 0
            };
        
        }
    }

}

