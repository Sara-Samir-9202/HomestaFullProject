using HomeFinish.Application.StoreProduct.DTOs;
using HomeFinish.Application.StoreProduct.Queries;
using HomeFinish.Domain.Shared.Repositories;
using MediatR;

namespace HomeFinish.Application.StoreProduct.Queries.Handlers
{
    public class GetStoreProductsByStoreIdQueryHandler : IRequestHandler<GetStoreProductsByStoreIdQuery, IEnumerable<StoreProductDto>>
    {
        private readonly IStoreProductRepository _repository;

        public GetStoreProductsByStoreIdQueryHandler(IStoreProductRepository repository)
        {
            _repository = repository;
        }

        public async Task<IEnumerable<StoreProductDto>> Handle(GetStoreProductsByStoreIdQuery request, CancellationToken cancellationToken)
        {
            var storeProducts = await _repository.GetProductsByStoreIdAsync(request.StoreId);

            return storeProducts.Select(sp => new StoreProductDto
            {
                StoreProductId = sp.StoreProductId,
                StoreId = sp.StoreId,
                StoreName = sp.Store?.Name,
                ProductId = sp.ProductId,
                ProductName = sp.Product?.Name,
                Price = sp.Price,
                Stock = sp.Stock,
                DeliveryTime = sp.DeliveryTime
            });
        }
    }
}