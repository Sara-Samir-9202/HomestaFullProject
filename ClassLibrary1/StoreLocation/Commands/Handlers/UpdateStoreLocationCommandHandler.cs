using HomeFinish.Domain.Shared.Repositories;
using MediatR;

namespace HomeFinish.Application.StoreLocation.Commands.Handlers
{
    public class UpdateStoreLocationCommandHandler : IRequestHandler<UpdateStoreLocationCommand, bool>
    {
        private readonly IStoreLocationRepo storeLocationRepo;

        public UpdateStoreLocationCommandHandler(IStoreLocationRepo storeLocationRepo)
        {
            this.storeLocationRepo = storeLocationRepo;
        }
        public async Task<bool> Handle(UpdateStoreLocationCommand request, CancellationToken cancellationToken)
        {
            var location = await storeLocationRepo.GetByIdAsync(request.LocationId);
            if (location == null) return false;

            location.StoreId = request.Dto.StoreId;
            location.Country = request.Dto.Country;
            location.City = request.Dto.City;
            location.Street = request.Dto.Street;
            storeLocationRepo.Update(location);
            await storeLocationRepo.SaveAsync();
            return true;
        }
    }
}
