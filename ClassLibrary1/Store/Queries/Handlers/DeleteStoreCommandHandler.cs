using HomeFinish.Application.Store.Commands;
using HomeFinish.Domain.Shared.Repositories;
using MediatR;

namespace HomeFinish.Application.Store.Handlers
{
    public class DeleteStoreCommandHandler : IRequestHandler<DeleteStoreCommand, bool>
    {
        private readonly IStoreRepository _storeRepository;

        public DeleteStoreCommandHandler(IStoreRepository storeRepository)
        {
            _storeRepository = storeRepository;
        }

        public async Task<bool> Handle(DeleteStoreCommand request, CancellationToken cancellationToken)
        {
            var store = await _storeRepository.GetByIdAsync(request.StoreId);

            // التحقق من أن المتجر يخص نفس الـ Seller
            if (store.SellerId != request.SellerId)
                throw new Exception("غير مصرح لك بحذف هذا المتجر");

            _storeRepository.Delete(store);
            await _storeRepository.SaveAsync();

            return true;
        }
    }
}