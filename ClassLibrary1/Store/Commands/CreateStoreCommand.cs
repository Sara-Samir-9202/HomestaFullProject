using HomeFinish.Application.Store.DTOs;
using MediatR;

namespace HomeFinish.Application.Store.Commands
{
    public class CreateStoreCommand : IRequest<StoreDto>
    {
        public string? Name { get; set; }
        public string? Phone { get; set; }

        public CreateStoreCommand(CreateStoreDto dto)
        {
            Name = dto.Name;
            Phone = dto.Phone;
        }
    }
}