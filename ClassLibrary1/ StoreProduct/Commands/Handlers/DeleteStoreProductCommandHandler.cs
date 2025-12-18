using HomeFinish.Application.StoreProduct.Commands;
using HomeFinish.Domain.Shared.Repositories;
using MediatR;

namespace HomeFinish.Application.StoreProduct.Commands.Handlers
{
    public class DeleteStoreProductCommandHandler : IRequestHandler<DeleteStoreProductCommand, bool>
    {
        private readonly IStoreProductRepository _repository;

        public DeleteStoreProductCommandHandler(IStoreProductRepository repository)
        {
            _repository = repository;
        }

        public async Task<bool> Handle(DeleteStoreProductCommand request, CancellationToken cancellationToken)
        {
            var storeProduct = await _repository.GetByIdAsync(request.StoreProductId);
            
            if (storeProduct == null)
                return false;

            _repository.Delete(storeProduct);
            await _repository.SaveAsync();
            return true;
        }
    }
}