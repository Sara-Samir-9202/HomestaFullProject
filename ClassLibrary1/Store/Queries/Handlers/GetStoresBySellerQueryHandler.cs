using HomeFinish.Application.Store.DTOs;
using HomeFinish.Application.Store.Queries;
using HomeFinish.Domain.Shared.Repositories;
using MediatR;

namespace HomeFinish.Application.Store.Handlers
{
    public class GetStoresBySellerQueryHandler : IRequestHandler<GetStoresBySellerQuery, List<StoreListDto>>
    {
        private readonly IStoreRepository _storeRepository;

        public GetStoresBySellerQueryHandler(IStoreRepository storeRepository)
        {
            _storeRepository = storeRepository;
        }

        public async Task<List<StoreListDto>> Handle(GetStoresBySellerQuery request, CancellationToken cancellationToken)
        {
            var stores = await _storeRepository.GetStoresBySellerId(request.SellerId);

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