using HomeFinish.Application.Store.DTOs;
using MediatR;

namespace HomeFinish.Application.Store.Commands
{
    public class UpdateStoreCommand : IRequest<StoreDto>
    {
        public int? StoreId { get; set; }
        public string? Name { get; set; }
        public string? Phone { get; set; }

        public UpdateStoreCommand(UpdateStoreDto dto)
        {
            StoreId = dto.StoreId;
            Name = dto.Name;
            Phone = dto.Phone;
        }
    }
}