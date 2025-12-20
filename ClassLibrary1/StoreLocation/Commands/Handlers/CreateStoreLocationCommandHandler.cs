using HomeFinish.Domain.Entities;
using HomeFinish.Domain.Shared.Repositories;
using MediatR;

namespace HomeFinish.Application.StoreLocation.Commands.Handlers
{
    public class CreateStoreLocationCommandHandler : IRequestHandler<CreateStoreLocationCommand, int>
    {
        private readonly IStoreLocationRepo storeLocationRepo;

        public CreateStoreLocationCommandHandler(IStoreLocationRepo storeLocationRepo)
        {
            this.storeLocationRepo = storeLocationRepo;
        }
        public async Task<int> Handle(CreateStoreLocationCommand request, CancellationToken cancellationToken)
        {
            var entity = new HomeFinish.Domain.Entities.StoreLocation
            {
                StoreId = request.Dto.StoreId,
                Country = request.Dto.Country,
                City = request.Dto.City,
                Street = request.Dto.Street
            };
            await storeLocationRepo.AddAsync(entity);
            await storeLocationRepo.SaveAsync();
            return entity.LocationId;
        }
    }
}
