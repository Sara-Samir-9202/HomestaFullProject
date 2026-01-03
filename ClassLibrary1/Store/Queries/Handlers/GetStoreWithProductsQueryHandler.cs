using HomeFinish.Application.Product.DTOs;
using HomeFinish.Application.Store.DTOs;
using HomeFinish.Application.Store.Queries;
using HomeFinish.Domain.Shared.Repositories;
using MediatR;

namespace HomeFinish.Application.Store.Handlers
{
    public class GetStoreWithProductsQueryHandler : IRequestHandler<GetStoreWithProductsQuery, StoreDetailsDto>
    {
        private readonly IStoreRepository _storeRepository;

        public GetStoreWithProductsQueryHandler(IStoreRepository storeRepository)
        {
            _storeRepository = storeRepository;
        }

        public async Task<StoreDetailsDto> Handle(GetStoreWithProductsQuery request, CancellationToken cancellationToken)
        {
            var store = await _storeRepository.GetStoreWithProducts(request.StoreId);

            if (store == null)
                throw new Exception("المتجر غير موجود");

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
                //TotalProducts = store.StoreProducts?.Count ?? 0
            };
        
        }
    }
}