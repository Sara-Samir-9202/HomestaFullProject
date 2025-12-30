using HomeFinish.Application.Store.DTOs;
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

            return new StoreDetailsDto
            {
                StoreId = store.StoreId,
                Name = store.Name,
                Phone = store.Phone,
                Email = store.Email,
                Address = store.Address,
                WorkingHours = store.WorkingHours,
                HasWhatsapp = store.HasWhatsapp,
                HasSms = store.HasSms,
                SellerId = store.SellerId,
                SellerName = store.Seller?.UserName,
               // TotalProducts = store.StoreProducts?.Count ?? 0
            };
        }
    }
}