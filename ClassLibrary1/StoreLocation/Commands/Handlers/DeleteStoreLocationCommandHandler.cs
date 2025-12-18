using HomeFinish.Domain.Shared.Repositories;
using MediatR;

namespace HomeFinish.Application.StoreLocation.Commands.Handlers
{
    public class DeleteStoreLocationCommandHandler : IRequestHandler<DeleteStoreLocationCommand, bool>
    {
        private readonly IStoreLocationRepo storeLocationRepo;

        public DeleteStoreLocationCommandHandler(IStoreLocationRepo storeLocationRepo)
        {
            this.storeLocationRepo = storeLocationRepo;
        }
        public async Task<bool> Handle(DeleteStoreLocationCommand request, CancellationToken cancellationToken)
        {
            var location = await storeLocationRepo.GetByIdAsync(request.LocationId);
            if (location == null) return false;

            storeLocationRepo.Delete(location);
            await storeLocationRepo.SaveAsync();
            return true;

        }
    }
}
