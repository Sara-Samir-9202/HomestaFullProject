using HomeFinish.Application.StoreProduct.Commands;
using HomeFinish.Application.StoreProduct.DTOs;
using HomeFinish.Domain.Shared.Repositories;
using MediatR;

namespace HomeFinish.Application.StoreProduct.Commands.Handlers
{
    public class UpdateStoreProductCommandHandler : IRequestHandler<UpdateStoreProductCommand, StoreProductDto>
    {
        private readonly IStoreProductRepository _repository;

        public UpdateStoreProductCommandHandler(IStoreProductRepository repository)
        {
            _repository = repository;
        }

        public async Task<StoreProductDto> Handle(UpdateStoreProductCommand request, CancellationToken cancellationToken)
        {
            var storeProduct = await _repository.GetByIdAsync(request.Dto.StoreProductId);
            
            if (storeProduct == null)
                throw new Exception("StoreProduct not found");

            storeProduct.Price = request.Dto.Price;
            storeProduct.Stock = request.Dto.Stock;
            storeProduct.DeliveryTime = request.Dto.DeliveryTime;

            _repository.Update(storeProduct);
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