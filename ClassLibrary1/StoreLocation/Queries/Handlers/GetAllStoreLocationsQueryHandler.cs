using HomeFinish.Application.StoreLocation.DTOs;
using HomeFinish.Domain.Shared.Repositories;
using MediatR;

namespace HomeFinish.Application.StoreLocation.Queries.Handlers
{
    public class GetAllStoreLocationsQueryHandler : IRequestHandler<GetAllStoreLocationsQuery, IEnumerable<StoreLocationDto>>
    {
        private readonly IStoreLocationRepo storeLocationRepo;

        public GetAllStoreLocationsQueryHandler(IStoreLocationRepo storeLocationRepo)
        {
            this.storeLocationRepo = storeLocationRepo;
        }
        public async Task<IEnumerable<StoreLocationDto>> Handle(GetAllStoreLocationsQuery request, CancellationToken cancellationToken)
        {
            var locations = await storeLocationRepo.GetAllAsync();
            return locations.Select(l=> new StoreLocationDto
            {
                LocationId = l.LocationId,
                StoreId = l.StoreId,
                Country = l.Country,
                City = l.City,
                Street = l.Street
            });
        }
    }
}
