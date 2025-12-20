using HomeFinish.Application.StoreProduct.DTOs;
using HomeFinish.Application.StoreProduct.Queries;
using HomeFinish.Domain.Shared.Repositories;
using MediatR;

namespace HomeFinish.Application.StoreProduct.Queries.Handlers
{
    public class GetStoreProductByIdQueryHandler : IRequestHandler<GetStoreProductByIdQuery, StoreProductDto>
    {
        private readonly IStoreProductRepository _repository;

        public GetStoreProductByIdQueryHandler(IStoreProductRepository repository)
        {
            _repository = repository;
        }

        public async Task<StoreProductDto> Handle(GetStoreProductByIdQuery request, CancellationToken cancellationToken)
        {
            var storeProduct = await _repository.GetByIdAsync(request.StoreProductId);

            if (storeProduct == null)
                return null;

            return new StoreProductDto
            {
                StoreProductId = storeProduct.StoreProductId,
                StoreId = storeProduct.StoreId,
                StoreName = storeProduct.Store?.Name,
                ProductId = storeProduct.ProductId,
                ProductName = storeProduct.Product?.Name,
                Price = storeProduct.Price,
                Stock = storeProduct.Stock,
                DeliveryTime = storeProduct.DeliveryTime
            };
        }
    }
}