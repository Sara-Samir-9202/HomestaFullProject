using HomeFinish.Application.Store.Commands;
using HomeFinish.Application.Store.DTOs;
using HomeFinish.Domain.Shared.Repositories;
using MediatR;

namespace HomeFinish.Application.Store.Handlers
{
    public class UpdateStoreCommandHandler : IRequestHandler<UpdateStoreCommand, StoreDto>
    {
        private readonly IStoreRepository _storeRepository;

        public UpdateStoreCommandHandler(IStoreRepository storeRepository)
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
    }
}