using HomeFinish.Application.Store.Commands;
using HomeFinish.Application.Store.DTOs;
using HomeFinish.Domain.Entities;
using HomeFinish.Domain.Shared.Repositories;
using MediatR;

namespace HomeFinish.Application.Store.Handlers
{

    public class CreateStoreCommandHandler : IRequestHandler<CreateStoreCommand, StoreDto>
    {
        private readonly IStoreRepository _storeRepository;

        public CreateStoreCommandHandler(IStoreRepository storeRepository)
        {
            _storeRepository = storeRepository;
        }

        public async Task<StoreDto> Handle(CreateStoreCommand request, CancellationToken cancellationToken)
        {
            var store = new HomeFinish.Domain.Entities.Store
            {
                Name = request.Name,
                Phone = request.Phone
            };

            // أضيف المتجر للـ DbSet
            await _storeRepository.AddAsync(store);

            // احفظ التغييرات عشان EF يولّد Id
            await _storeRepository.SaveAsync();

            // ارجع الـ DTO مع الـ Id الصحيح
            return new StoreDto
            {
                StoreId = store.StoreId, // دلوقتي Id متولد
                Name = store.Name,
                Phone = store.Phone
            };
        }

    }
}