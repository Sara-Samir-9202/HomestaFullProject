using HomeFinish.Application.StoreProduct.Commands;
using HomeFinish.Application.StoreProduct.DTOs;
using HomeFinish.Domain.Shared.Repositories;
using MediatR;

namespace HomeFinish.Application.StoreProduct.Commands.Handlers
{
    public class CreateStoreProductCommandHandler : IRequestHandler<CreateStoreProductCommand, StoreProductDto>
    {
        private readonly IStoreProductRepository _repository;

        public CreateStoreProductCommandHandler(IStoreProductRepository repository)
        {
            _repository = repository;
        }

        public async Task<StoreProductDto> Handle(CreateStoreProductCommand request, CancellationToken cancellationToken)
        {
            var storeProduct = new Domain.Entities.StoreProduct
            {
                StoreId = request.Dto.StoreId,
                ProductId = request.Dto.ProductId,
                Price = request.Dto.Price,
                Stock = request.Dto.Stock,
                DeliveryTime = request.Dto.DeliveryTime
            };

            await _repository.AddAsync(storeProduct);
            await _repository.SaveAsync();

            return new StoreProductDto
            {
                StoreProductId = storeProduct.StoreProductId,
                StoreId = storeProduct.StoreId,
                ProductId = storeProduct.ProductId,
                Price = storeProduct.Price,
                Stock = storeProduct.Stock,
                DeliveryTime = storeProduct.DeliveryTime
            };
        }
    }
}