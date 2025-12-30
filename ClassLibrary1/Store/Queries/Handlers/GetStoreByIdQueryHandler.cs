/*using HomeFinish.Application.Store.DTOs;
using HomeFinish.Application.Store.Queries;
using HomeFinish.Domain.Shared.Repositories;
using MediatR;

namespace HomeFinish.Application.Store.Handlers
{
    public class GetStoreByIdQueryHandler : IRequestHandler<GetStoreByIdQuery, StoreDetailsDto>
    {
        private readonly IStoreRepository _storeRepository;

        public GetStoreByIdQueryHandler(IStoreRepository storeRepository)
        {
            _storeRepository = storeRepository;
        }

        public async Task<StoreDetailsDto> Handle(GetStoreByIdQuery request, CancellationToken cancellationToken)
        {
            var store = await _storeRepository.GetByIdAsync(request.StoreId);

            if (store == null)
                return null;

            return new StoreDetailsDto
            {
                StoreId = store.StoreId,
                Name = store.Name,
                Phone = store.Phone,
                TotalProducts = store.StoreProducts?.Count ?? 0,
                TotalLocations = store.StoreLocations?.Count ?? 0
            };
        }
    }
}*/
using HomeFinish.Application.Store.DTOs;
using HomeFinish.Application.Store.Queries;
using HomeFinish.Domain.Shared.Repositories;
using MediatR;

namespace HomeFinish.Application.Store.Handlers
{
    // نغير نوع الـ StoreDetailsDto ليكون nullable
    public class GetStoreByIdQueryHandler : IRequestHandler<GetStoreByIdQuery, StoreDetailsDto?>
    {
        private readonly IStoreRepository _storeRepository;

        public GetStoreByIdQueryHandler(IStoreRepository storeRepository)
        {
            _storeRepository = storeRepository;
        }

        public async Task<StoreDetailsDto?> Handle(GetStoreByIdQuery request, CancellationToken cancellationToken)
        {
            var store = await _storeRepository.GetByIdAsync(request.StoreId);

            if (store == null)
                return null; // دلوقتي null مقبول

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
