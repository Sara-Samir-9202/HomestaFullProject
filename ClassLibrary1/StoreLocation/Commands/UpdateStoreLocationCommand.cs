using HomeFinish.Application.StoreLocation.DTOs;
using MediatR;

namespace HomeFinish.Application.StoreLocation.Commands
{
    public class UpdateStoreLocationCommand:IRequest<bool>
    {
        public int LocationId { get; }
        public UpdateStoreLocationDto Dto { get; }

        public UpdateStoreLocationCommand(int locationId, UpdateStoreLocationDto dto)
        {
            LocationId = locationId;
            Dto = dto;
        }
    }
}
