using HomeFinish.Application.StoreLocation.DTOs;
using HomeFinish.Domain.Shared.Repositories;
using MediatR;

namespace HomeFinish.Application.StoreLocation.Queries.Handlers
{
    public class GetStoreLocationByIdQueryHandler : IRequestHandler<GetStoreLocationByIdQuery, StoreLocationDto>
    {
        private readonly IStoreLocationRepo storeLocationRepo;

        public GetStoreLocationByIdQueryHandler(IStoreLocationRepo storeLocationRepo)
        {
            this.storeLocationRepo = storeLocationRepo;
        }
        public async Task<StoreLocationDto> Handle(GetStoreLocationByIdQuery request, CancellationToken cancellationToken)
        {
            var location = await storeLocationRepo.GetByIdAsync(request.LocationId);
            if (location == null) return null;

            return new StoreLocationDto
            {
                LocationId = location.LocationId,
                StoreId = location.StoreId,
                Country = location.Country,
                City = location.City,
                Street = location.Street,
            };
        }
    }
}
