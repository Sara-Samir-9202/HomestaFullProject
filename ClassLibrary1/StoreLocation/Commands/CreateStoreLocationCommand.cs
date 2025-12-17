using HomeFinish.Application.StoreLocation.DTOs;
using MediatR;

namespace HomeFinish.Application.StoreLocation.Commands
{
    public class CreateStoreLocationCommand:IRequest<int>
    {
        public CreateStoreLocationDto Dto { get; }

        public CreateStoreLocationCommand(CreateStoreLocationDto dto)
        {
            Dto = dto;
        }
    }
}
