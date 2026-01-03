using HomeFinish.Application.Store.DTOs;
using HomeFinish.Application.Store.Queries;
using HomeFinish.Domain.Shared.Repositories;
using MediatR;

namespace HomeFinish.Application.Store.Handlers
{
    public class GetAllStoresQueryHandler : IRequestHandler<GetAllStoresQuery, List<StoreListDto>>
    {
        private readonly IStoreRepository _storeRepository;

        public GetAllStoresQueryHandler(IStoreRepository storeRepository)
        {
            _storeRepository = storeRepository;
        }

        public async Task<List<StoreListDto>> Handle(GetAllStoresQuery request, CancellationToken cancellationToken)
        {
            var stores = await _storeRepository.GetAllAsync();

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