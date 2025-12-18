using HomeFinish.Application.Store.Commands;
using HomeFinish.Application.Store.DTOs;
using HomeFinish.Domain.Shared.Repositories;
using MediatR;
using System;
using System.Threading;
using System.Threading.Tasks;

namespace HomeFinish.Application.Store.Handlers
{
    public class DeleteStoreCommandHandler : IRequestHandler<DeleteStoreCommand, bool>
    {
        private readonly IStoreRepository _storeRepository;

        public DeleteStoreCommandHandler(IStoreRepository storeRepository)
        {
            _storeRepository = storeRepository;
        }

        public async Task<StoreDto> Handle(UpdateStoreCommand request, CancellationToken cancellationToken)
        {
            var store = await _storeRepository.GetByIdAsync(request.StoreId);

            if (store == null)
                throw new Exception("المتجر غير موجود");

            store.Name = request.Name;
            store.Phone = request.Phone;

            _storeRepository.Update(store);
            await _storeRepository.SaveAsync();

            return new StoreDto
            {
                StoreId = store.StoreId,
                Name = store.Name,
                Phone = store.Phone
            };
        }

        public async Task<bool> Handle(DeleteStoreCommand request, CancellationToken cancellationToken)
        {
            var store = await _storeRepository.GetByIdAsync(request.StoreId);
            if (store == null)
                throw new Exception("المتجر غير موجود");

            _storeRepository.Delete(store);
            await _storeRepository.SaveAsync();

            return true;
        }
    }
}
